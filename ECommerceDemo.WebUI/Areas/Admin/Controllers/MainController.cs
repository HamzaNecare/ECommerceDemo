using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Models;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MainController : Controller
    {
        // Stoğu bu sayıya düşen ürünler ana ekranda uyarı olarak listelenir.
        public const int LowStockLimit = 10;
        private const int ListSize = 10;
        private const int ChartDays = 30;

        private readonly DatabaseContext _context;

        public MainController(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);
            var chartStart = today.AddDays(1 - ChartDays);

            var orders = _context.Orders.AsNoTracking().Where(o => o.Status != OrderStatus.Cancelled && o.Status != OrderStatus.Returned);
            var monthOrders = orders.Where(o => o.CreateDate >= monthStart);
            var lowStock = _context.Products.AsNoTracking().Where(p => p.IsActive && p.Stock <= LowStockLimit);

            var days = await orders.Where(o => o.CreateDate >= chartStart)
                .GroupBy(o => o.CreateDate.Date)
                .Select(g => new DailyRevenue { Date = g.Key, OrderCount = g.Count(), Revenue = g.Sum(o => o.TotalPrice) })
                .ToDictionaryAsync(d => d.Date);

            return View(new DashboardViewModel
            {
                PreparingCount = await orders.CountAsync(o => o.Status == OrderStatus.Preparing),
                MonthOrderCount = await monthOrders.CountAsync(),
                TotalOrderCount = await orders.CountAsync(),
                MonthRevenue = await monthOrders.SumAsync(o => o.TotalPrice),
                TotalRevenue = await orders.SumAsync(o => o.TotalPrice),
                TestOrderCount = await orders.CountAsync(o => o.PaymentType == PaymentSimulator.PaymentType),
                ReturnRequestCount = await orders.CountAsync(o => o.Status == OrderStatus.ReturnRequested),
                PendingReviewCount = await _context.ProductReviews.CountAsync(r => !r.IsApproved),
                LowStockCount = await lowStock.CountAsync(),
                OutOfStockCount = await lowStock.CountAsync(p => p.Stock <= 0),
                LastOrders = await _context.Orders.AsNoTracking().OrderByDescending(o => o.Id).Take(ListSize).ToListAsync(),
                LowStockProducts = await lowStock.OrderBy(p => p.Stock).ThenBy(p => p.Name).Take(ListSize).ToListAsync(),
                // Siparişi olmayan günler grafikte sıfır olarak yer alır.
                Days = Enumerable.Range(0, ChartDays).Select(i => chartStart.AddDays(i))
                    .Select(d => days.GetValueOrDefault(d) ?? new DailyRevenue { Date = d }).ToList()
            });
        }
    }
}
