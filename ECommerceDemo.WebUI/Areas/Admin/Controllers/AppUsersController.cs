using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Utils;

namespace ECommerceDemo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AppUsersController : Controller
    {
        private readonly DatabaseContext _context;

        public AppUsersController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: Admin/AppUsers
        public async Task<IActionResult> Index()
        {
            return View(await _context.AppUsers.ToListAsync());
        }

        // GET: Admin/AppUsers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appUser = await _context.AppUsers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (appUser == null)
            {
                return NotFound();
            }

            return View(appUser);
        }

        // GET: Admin/AppUsers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/AppUsers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AppUser appUser)
        {
            await CheckEmailAsync(appUser);

            if (ModelState.IsValid)
            {
                appUser.Password = PasswordHelper.Hash(appUser.Password);
                _context.Add(appUser);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(appUser);
        }

        // GET: Admin/AppUsers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appUser = await _context.AppUsers.FindAsync(id);
            if (appUser == null)
            {
                return NotFound();
            }
            return View(appUser);
        }

        // POST: Admin/AppUsers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AppUser appUser)
        {
            if (id != appUser.Id)
            {
                return NotFound();
            }

            // Şifre boş bırakılırsa mevcut şifre korunur.
            ModelState.Remove(nameof(AppUser.Password));
            await CheckEmailAsync(appUser);

            if (IsCurrentUser(id) && (!appUser.IsActive || !appUser.IsAdmin))
            {
                ModelState.AddModelError("", "Kendi hesabınızı pasif yapamaz veya adminlikten çıkaramazsınız!");
            }

            if (ModelState.IsValid)
            {
                var currentPassword = await _context.AppUsers.Where(u => u.Id == id).Select(u => u.Password).FirstOrDefaultAsync();
                if (currentPassword == null)
                {
                    return NotFound();
                }
                appUser.Password = string.IsNullOrEmpty(appUser.Password) ? currentPassword : PasswordHelper.Hash(appUser.Password);

                try
                {
                    _context.Update(appUser);
                    await _context.SaveChangesAsync();
                    if (IsCurrentUser(id))
                    {
                        await AuthHelper.SignInAsync(HttpContext, appUser); // Kendi şifresini değiştiren admin dışarıda kalmasın
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AppUserExists(appUser.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(appUser);
        }

        // GET: Admin/AppUsers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appUser = await _context.AppUsers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (appUser == null)
            {
                return NotFound();
            }

            return View(appUser);
        }

        // POST: Admin/AppUsers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var appUser = await _context.AppUsers.FindAsync(id);
            if (appUser != null)
            {
                if (IsCurrentUser(id))
                {
                    ModelState.AddModelError("", "Kendi hesabınızı silemezsiniz!");
                    return View(appUser);
                }
                if (await _context.Orders.AnyAsync(o => o.AppUserId == id))
                {
                    ModelState.AddModelError("", "Siparişi olan kullanıcı silinemez. Girişini engellemek için pasif yapabilirsiniz.");
                    return View(appUser);
                }
                _context.AppUsers.Remove(appUser);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool IsCurrentUser(int id)
        {
            return AuthHelper.GetUserId(User) == id;
        }

        private async Task CheckEmailAsync(AppUser appUser)
        {
            if (appUser.Email == null)
            {
                return;
            }
            appUser.Email = AuthHelper.NormalizeEmail(appUser.Email);
            if (await _context.AppUsers.AnyAsync(u => u.Email == appUser.Email && u.Id != appUser.Id))
            {
                ModelState.AddModelError(nameof(AppUser.Email), "Bu email adresi başka bir kullanıcıda kayıtlı!");
            }
        }

        private bool AppUserExists(int id)
        {
            return _context.AppUsers.Any(e => e.Id == id);
        }
    }
}
