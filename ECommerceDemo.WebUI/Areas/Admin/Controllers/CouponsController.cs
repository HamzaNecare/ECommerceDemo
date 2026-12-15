using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CouponsController : Controller
    {
        private const string FormFields = "Code,Type,Value,MinTotal,EndDate,UsageLimit,IsActive";

        private readonly DatabaseContext _context;

        public CouponsController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: Admin/Coupons
        public async Task<IActionResult> Index()
        {
            return View(await _context.Coupons.AsNoTracking().OrderByDescending(c => c.Id).ToListAsync());
        }

        // GET: Admin/Coupons/Create
        public IActionResult Create()
        {
            return View(new Coupon());
        }

        // POST: Admin/Coupons/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(FormFields)] Coupon form)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }
            form.Code = CouponHelper.Normalize(form.Code);
            _context.Add(form);
            return await TrySaveAsync() ? RedirectToAction(nameof(Index)) : View(form);
        }

        // GET: Admin/Coupons/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var coupon = await _context.Coupons.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            return coupon == null ? NotFound() : View(coupon);
        }

        // POST: Admin/Coupons/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind(FormFields)] Coupon form)
        {
            var coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.Id == id);
            if (coupon == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            // Kullanım sayısı forma yazılmaz; bu sırada gelen siparişlerin sayısı ezilmesin.
            coupon.Code = CouponHelper.Normalize(form.Code);
            coupon.Type = form.Type;
            coupon.Value = form.Value;
            coupon.MinTotal = form.MinTotal;
            coupon.EndDate = form.EndDate;
            coupon.UsageLimit = form.UsageLimit;
            coupon.IsActive = form.IsActive;
            return await TrySaveAsync() ? RedirectToAction(nameof(Index)) : View(form);
        }

        // GET: Admin/Coupons/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var coupon = await _context.Coupons.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            return coupon == null ? NotFound() : View(coupon);
        }

        // POST: Admin/Coupons/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _context.Coupons.Where(c => c.Id == id).ExecuteDeleteAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> TrySaveAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 }) // Kod benzersiz olmalı
            {
                ModelState.AddModelError(nameof(Coupon.Code), "Bu kodla zaten bir kupon var!");
                return false;
            }
        }
    }
}
