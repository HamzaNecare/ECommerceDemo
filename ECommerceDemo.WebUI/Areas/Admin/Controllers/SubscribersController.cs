using ECommerceDemo.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SubscribersController : Controller
    {
        private readonly DatabaseContext _context;

        public SubscribersController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: Admin/Subscribers
        public async Task<IActionResult> Index()
        {
            return View(await _context.Subscribers.AsNoTracking().OrderByDescending(s => s.Id).ToListAsync());
        }

        // GET: Admin/Subscribers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var subscriber = await _context.Subscribers.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
            if (subscriber == null)
            {
                return NotFound();
            }
            return View(subscriber);
        }

        // POST: Admin/Subscribers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _context.Subscribers.Where(s => s.Id == id).ExecuteDeleteAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
