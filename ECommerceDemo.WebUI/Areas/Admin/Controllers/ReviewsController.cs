using ECommerceDemo.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ReviewsController : Controller
    {
        private readonly DatabaseContext _context;

        public ReviewsController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: Admin/Reviews
        public async Task<IActionResult> Index()
        {
            // Onay bekleyenler üstte
            return View(await _context.ProductReviews.AsNoTracking().Include(r => r.Product).Include(r => r.AppUser)
                .OrderBy(r => r.IsApproved).ThenByDescending(r => r.CreateDate).ToListAsync());
        }

        // POST: Admin/Reviews/SetApproval/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetApproval(int id, bool approved, long version)
        {
            // version: ekranda görülen yorumun tarihi. Üye yorumunu bu arada değiştirdiyse okunmamış metin onaylanmaz.
            var date = new DateTime(Math.Clamp(version, 0, DateTime.MaxValue.Ticks));
            int updated = await _context.ProductReviews.Where(r => r.Id == id && r.CreateDate == date)
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.IsApproved, approved));
            if (updated == 0)
            {
                TempData["Uyari"] = "Yorum bu arada değiştirilmiş veya silinmiş. Lütfen son hâline yeniden bakın.";
            }
            else
            {
                TempData["Mesaj"] = approved ? "Yorum yayınlandı." : "Yorum yayından kaldırıldı.";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Reviews/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var review = await _context.ProductReviews.AsNoTracking().Include(r => r.Product).Include(r => r.AppUser)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (review == null)
            {
                return NotFound();
            }
            return View(review);
        }

        // POST: Admin/Reviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _context.ProductReviews.Where(r => r.Id == id).ExecuteDeleteAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
