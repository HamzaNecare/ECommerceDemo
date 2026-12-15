using ECommerceDemo.Data;
using ECommerceDemo.Models;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoginController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly AttemptLimiter _limiter;

        public LoginController(DatabaseContext context, AttemptLimiter limiter)
        {
            _context = context;
            _limiter = limiter;
        }

        // GET: Admin/Login
        [AllowAnonymous]
        public IActionResult Index(string? returnUrl)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST: Admin/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginViewModel model)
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

            var user = await _context.AppUsers
                .FirstOrDefaultAsync(u => u.Email == email && u.IsActive && u.IsAdmin);
            if (user == null || !PasswordHelper.Verify(user.Password, model.Password))
            {
                ModelState.AddModelError("", "Email veya şifre hatalı!");
                return View(model);
            }

            _limiter.LoginSucceeded(HttpContext, email);
            await AuthHelper.SignInAsync(HttpContext, user);

            return Url.IsLocalUrl(model.ReturnUrl) ? Redirect(model.ReturnUrl) : RedirectToAction("Index", "Main");
        }

        // POST: Admin/Login/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
