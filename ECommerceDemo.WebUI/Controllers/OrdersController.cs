using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private const int MaxReasonLength = 500;

        private readonly DatabaseContext _context;
        private readonly EmailService _email;

        public OrdersController(DatabaseContext context, EmailService email)
        {
            _context = context;
            _email = email;
        }

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            int userId = AuthHelper.GetUserId(User);
            return View(await _context.Orders.AsNoTracking().Include(o => o.Lines)
                .Where(o => o.AppUserId == userId).OrderByDescending(o => o.Id).ToListAsync());
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            var order = await FindOwnOrderAsync(id);
            return order == null ? NotFound() : View(order);
        }

        // POST: Orders/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            if (await FindOwnOrderAsync(id) == null)
            {
                return NotFound();
            }

            var order = await OrderHelper.ChangeStatusAsync(_context, id, [OrderStatus.Preparing], OrderStatus.Cancelled);
            if (order == null)
            {
                TempData["Uyari"] = "Bu sipariş artık iptal edilemiyor.";
            }
            else
            {
                SendStatusEmail(order);
                TempData["Mesaj"] = "Siparişiniz iptal edildi.";
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Orders/Return/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id, string? reason)
        {
            var current = await FindOwnOrderAsync(id);
            if (current == null)
            {
                return NotFound();
            }

            reason = reason?.Trim();
            if (string.IsNullOrEmpty(reason) || reason.Length > MaxReasonLength)
            {
                TempData["Uyari"] = $"Lütfen iade nedenini en fazla {MaxReasonLength} karakterle yazın.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var order = OrderHelper.CanReturn(current)
                ? await OrderHelper.ChangeStatusAsync(_context, id, [OrderStatus.Delivered], OrderStatus.ReturnRequested, o => o.ReturnReason = reason)
                : null;
            if (order == null)
            {
                TempData["Uyari"] = "Bu sipariş için iade istenemiyor.";
            }
            else
            {
                SendStatusEmail(order);
                TempData["Mesaj"] = "İade isteğiniz alındı.";
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // Müşteri yalnızca kendi siparişini görebilir ve değiştirebilir.
        private Task<Order?> FindOwnOrderAsync(int? id)
        {
            int userId = AuthHelper.GetUserId(User);
            return _context.Orders.AsNoTracking().Include(o => o.Lines)
                .FirstOrDefaultAsync(o => o.Id == id && o.AppUserId == userId);
        }

        private void SendStatusEmail(Order order)
        {
            _email.Enqueue(EmailTemplates.OrderStatusChanged(order, _email.GetLink(Request, Url.Action(nameof(Details), new { id = order.Id })!)));
        }
    }
}
