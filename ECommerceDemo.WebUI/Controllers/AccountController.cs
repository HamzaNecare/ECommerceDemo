using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Models;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly AttemptLimiter _limiter;
        private readonly EmailService _email;
        private readonly PasswordResetTokens _resetTokens;

        public AccountController(DatabaseContext context, AttemptLimiter limiter, EmailService email, PasswordResetTokens resetTokens)
        {
            _context = context;
            _limiter = limiter;
            _email = email;
            _resetTokens = resetTokens;
        }

        // GET: Account
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();
            return View(new ProfileViewModel { Name = user.Name, Surname = user.Surname, Phone = user.Phone, Email = user.Email });
        }

        // POST: Account
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            var user = await GetCurrentUserAsync();
            if (!ModelState.IsValid)
            {
                model.Email = user.Email;
                return View(model);
            }

            user.Name = model.Name;
            user.Surname = model.Surname;
            user.Phone = model.Phone;
            await _context.SaveChangesAsync();
            await AuthHelper.SignInAsync(HttpContext, user); // Menüdeki ad da güncellensin

            TempData["Mesaj"] = "Bilgileriniz güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Account/ChangePassword
        public IActionResult ChangePassword()
        {
            return View();
        }

        // POST: Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await GetCurrentUserAsync();
            if (!PasswordHelper.Verify(user.Password, model.CurrentPassword))
            {
                ModelState.AddModelError(nameof(model.CurrentPassword), "Mevcut şifre hatalı!");
                return View(model);
            }

            user.Password = PasswordHelper.Hash(model.NewPassword);
            await _context.SaveChangesAsync();
            await AuthHelper.SignInAsync(HttpContext, user); // Diğer cihazlardaki oturumlar kapanır, bu oturum açık kalır

            TempData["Mesaj"] = "Şifreniz değiştirildi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Account/Register
        [AllowAnonymous]
        public IActionResult Register(string? returnUrl)
        {
            return IsSignedIn() ? RedirectToLocal(returnUrl) : View(new RegisterViewModel { ReturnUrl = returnUrl });
        }

        // POST: Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new AppUser
            {
                Name = model.Name,
                Surname = model.Surname,
                Email = AuthHelper.NormalizeEmail(model.Email),
                Phone = model.Phone,
                Password = PasswordHelper.Hash(model.Password),
                IsActive = true,
                IsAdmin = false
            };
            _context.Add(user);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 }) // Email benzersiz olmalı
            {
                ModelState.AddModelError(nameof(model.Email), "Bu email adresiyle zaten bir üyelik var!");
                return View(model);
            }

            await AuthHelper.SignInAsync(HttpContext, user);
            return RedirectToLocal(model.ReturnUrl);
        }

        // GET: Account/Login
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl)
        {
            return IsSignedIn() ? RedirectToLocal(returnUrl) : View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST: Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var email = AuthHelper.NormalizeEmail(model.Email);
            if (!_limiter.TryLogin(HttpContext, email))
            {
                ModelState.AddModelError("", AttemptLimiter.Message);
                return View(model);
            }

            var user = await _context.AppUsers.FirstOrDefaultAsync(u => u.Email == email && u.IsActive);
            if (user == null || !PasswordHelper.Verify(user.Password, model.Password))
            {
                ModelState.AddModelError("", "Email veya şifre hatalı!");
                return View(model);
            }

            _limiter.LoginSucceeded(HttpContext, email);
            await AuthHelper.SignInAsync(HttpContext, user);
            return RedirectToLocal(model.ReturnUrl);
        }

        // GET: Account/ForgotPassword
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // POST: Account/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (!_limiter.TryRequestReset(HttpContext))
            {
                ModelState.AddModelError("", AttemptLimiter.Message);
                return View(model);
            }

            // Üyelik olsun olmasın aynı sayfa gösterilir; kimin üye olduğu buradan öğrenilemez.
            var email = AuthHelper.NormalizeEmail(model.Email);
            var user = await _context.AppUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email && u.IsActive);
            if (user != null && _limiter.TrySendReset(email))
            {
                string path = Url.Action(nameof(ResetPassword), new { token = _resetTokens.Create(user) })!;
                _email.Enqueue(EmailTemplates.PasswordReset(user, _email.GetLink(Request, path)));
            }
            return RedirectToAction(nameof(ForgotPasswordSent));
        }

        // GET: Account/ForgotPasswordSent
        [AllowAnonymous]
        public IActionResult ForgotPasswordSent()
        {
            return View();
        }

        // GET: Account/ResetPassword?token=...
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(string? token)
        {
            Response.Headers["Referrer-Policy"] = "no-referrer"; // Adresteki kod başka sitelere iletilmesin
            return await _resetTokens.FindUserAsync(_context, token) == null
                ? View("ResetPasswordInvalid")
                : View(new ResetPasswordViewModel { Token = token });
        }

        // POST: Account/ResetPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            var user = await _resetTokens.FindUserAsync(_context, model.Token);
            if (user == null)
            {
                return View("ResetPasswordInvalid");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            user.Password = PasswordHelper.Hash(model.NewPassword); // Açık oturumlar ve eski bağlantılar da geçersiz olur
            await _context.SaveChangesAsync();
            _limiter.LoginSucceeded(HttpContext, user.Email); // Şifresini unutup sınıra takılan kişi hemen girebilsin

            TempData["Mesaj"] = "Şifreniz değiştirildi. Yeni şifrenizle giriş yapabilirsiniz.";
            return RedirectToAction(nameof(Login));
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        private bool IsSignedIn()
        {
            return User.Identity?.IsAuthenticated == true;
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction("Index", "Home");
        }

        private Task<AppUser> GetCurrentUserAsync()
        {
            int userId = AuthHelper.GetUserId(User);
            return _context.AppUsers.FirstAsync(u => u.Id == userId);
        }
    }
}
