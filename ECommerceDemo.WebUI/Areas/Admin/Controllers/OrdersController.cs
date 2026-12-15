using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrdersController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly EmailService _email;

        public OrdersController(DatabaseContext context, EmailService email)
        {
            _context = context;
            _email = email;
        }

        // GET: Admin/Orders?status=5
        public async Task<IActionResult> Index(OrderStatus? status)
        {
            ViewData["Status"] = status;
            return View(await _context.Orders.AsNoTracking().Where(o => status == null || o.Status == status).OrderByDescending(o => o.Id).ToListAsync());
        }

        // GET: Admin/Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            var order = await _context.Orders.AsNoTracking().Include(o => o.AppUser).Include(o => o.Lines)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }

        // POST: Admin/Orders/UpdateStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, OrderStatus status, [StringLength(50)] string? cargoCompany, [StringLength(50)] string? trackingNumber)
        {
            if (!ModelState.IsValid || !OrderHelper.ManualStatuses.Contains(status))
            {
                return BadRequest();
            }

            cargoCompany = cargoCompany?.Trim();
            trackingNumber = trackingNumber?.Trim();
            var old = await _context.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);
            var order = await OrderHelper.ChangeStatusAsync(_context, id, OrderHelper.OpenStatuses, status, o =>
            {
                o.CargoCompany = cargoCompany;
                o.TrackingNumber = trackingNumber;
            });
            if (old == null || order == null)
            {
                TempData["Uyari"] = "Sipariş bulunamadı veya iptal/iade durumunda, buradan değiştirilemez!";
                return RedirectToAction(nameof(Index));
            }

            // Müşteriye durum değişince, bir de kargodaki siparişin takip bilgisi düzeltilince haber verilir.
            bool cargoChanged = status == OrderStatus.Shipped && (old.CargoCompany != cargoCompany || old.TrackingNumber != trackingNumber);
            if (status != OrderStatus.Preparing && (old.Status != status || cargoChanged))
            {
                _email.Enqueue(EmailTemplates.OrderStatusChanged(order, GetCustomerLink(id)));
            }

            TempData["Mesaj"] = status == OrderStatus.Cancelled ? "Sipariş iptal edildi, ürünler stoğa geri eklendi." : "Sipariş durumu güncellendi.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Admin/Orders/AnswerReturn/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnswerReturn(int id, bool accepted, [StringLength(500)] string? answer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            answer = answer?.Trim();
            if (!accepted && string.IsNullOrEmpty(answer))
            {
                TempData["Uyari"] = "İadeyi reddederken müşteriye nedenini yazın.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var order = await OrderHelper.ChangeStatusAsync(_context, id, [OrderStatus.ReturnRequested],
                accepted ? OrderStatus.Returned : OrderStatus.Delivered, o => o.ReturnAnswer = answer);
            if (order == null)
            {
                TempData["Uyari"] = "Bu siparişte cevap bekleyen bir iade isteği yok.";
                return RedirectToAction(nameof(Index));
            }

            string link = GetCustomerLink(id);
            _email.Enqueue(accepted ? EmailTemplates.OrderStatusChanged(order, link) : EmailTemplates.ReturnRejected(order, link));
            TempData["Mesaj"] = accepted ? "İade kabul edildi, ürünler stoğa geri eklendi." : "İade reddedildi, sipariş teslim edildi durumuna döndü.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // E-postadaki bağlantı panele değil, müşterinin kendi sipariş sayfasına gider.
        private string GetCustomerLink(int id)
        {
            return _email.GetLink(Request, Url.Action("Details", "Orders", new { area = "", id })!);
        }
    }
}
