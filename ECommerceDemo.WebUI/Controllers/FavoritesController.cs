using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Controllers
{
    [Authorize]
    public class FavoritesController : Controller
    {
        private readonly DatabaseContext _context;

        public FavoritesController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: Favorites
        public async Task<IActionResult> Index()
        {
            int userId = AuthHelper.GetUserId(User);
            return View(await _context.Favorites.AsNoTracking()
                .Where(f => f.AppUserId == userId && f.Product!.IsActive)
                .OrderByDescending(f => f.Id).Select(f => f.Product!).ToListAsync());
        }

        // POST: Favorites (id: ürün, favorite: eklensin mi, çıkarılsın mı)
        // site.js bu isteği sayfayı yenilemeden gönderir; JavaScript kapalıysa form normal çalışır.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(int id, bool favorite, string? returnUrl)
        {
            int userId = AuthHelper.GetUserId(User);
            if (!favorite)
            {
                await _context.Favorites.Where(f => f.AppUserId == userId && f.ProductId == id).ExecuteDeleteAsync();
            }
            else if (!await _context.Products.AnyAsync(p => p.Id == id && p.IsActive))
            {
                return NotFound();
            }
            else if (!await _context.Favorites.AnyAsync(f => f.AppUserId == userId && f.ProductId == id))
            {
                _context.Add(new Favorite { AppUserId = userId, ProductId = id });
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
                {
                    // Düğmeye iki kez basıldı, ürün zaten favorilerde
                }
            }

            if (Request.Headers.XRequestedWith == "XMLHttpRequest")
            {
                return NoContent();
            }
            return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction(nameof(Index));
        }
    }
}
