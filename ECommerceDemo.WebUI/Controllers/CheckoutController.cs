using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Models;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly EmailService _email;

        public CheckoutController(DatabaseContext context, EmailService email)
        {
            _context = context;
            _email = email;
        }

        // GET: Checkout
        public async Task<IActionResult> Index()
        {
            var cart = await CartHelper.LoadAsync(HttpContext, _context);
            if (cart.Lines.Count == 0)
            {
                return RedirectToEmptyCart(cart);
            }

            // Form, son siparişin adresiyle; ilk siparişse üyelik bilgileriyle dolu gelir.
            int userId = AuthHelper.GetUserId(User);
            var user = await _context.AppUsers.AsNoTracking().FirstAsync(u => u.Id == userId);
            var last = await _context.Orders.AsNoTracking().Where(o => o.AppUserId == userId).OrderByDescending(o => o.Id).FirstOrDefaultAsync();
            return View(new CheckoutViewModel
            {
                FullName = last?.FullName ?? $"{user.Name} {user.Surname}",
                Phone = last?.Phone ?? user.Phone ?? "",
                City = last?.City ?? "",
                District = last?.District ?? "",
                Address = last?.Address ?? "",
                CheckoutKey = Guid.NewGuid(),
                ExpectedTotal = cart.Total,
                Cart = cart
            });
        }

        // POST: Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CheckoutViewModel model)
        {
            // Aynı form ikinci kez gönderildiyse yeni sipariş açılmaz, ilk sipariş gösterilir.
            if (await FindOrderIdAsync(model.CheckoutKey) is int existingId)
            {
                return RedirectToOrder(existingId);
            }

            model.Cart = await CartHelper.LoadAsync(HttpContext, _context);
            if (model.Cart.Lines.Count == 0)
            {
                return RedirectToEmptyCart(model.Cart);
            }

            bool cartChanged = model.Cart.Warnings.Count > 0 || model.ExpectedTotal != model.Cart.Total;
            ModelState.Remove(nameof(model.ExpectedTotal));
            model.ExpectedTotal = model.Cart.Total;
            if (model.CheckoutKey == Guid.Empty)
            {
                ModelState.Remove(nameof(model.CheckoutKey));
                model.CheckoutKey = Guid.NewGuid();
            }
            if (cartChanged)
            {
                ModelState.AddModelError("", "Sepetinizdeki ürün, fiyat, stok veya kupon bilgisi değişti. Yeni toplamı kontrol edip tekrar onaylayın.");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int userId = AuthHelper.GetUserId(User);
            string email = await _context.AppUsers.Where(u => u.Id == userId).Select(u => u.Email).FirstAsync();

            // Stok düşme, ödeme ve sipariş kaydı birlikte olur: biri olmazsa hiçbiri kaydedilmez.
            await using var transaction = await _context.Database.BeginTransactionAsync();
            foreach (var line in model.Cart.Lines.OrderBy(l => l.Product.Id))
            {
                int updated = await _context.Products
                    .Where(p => p.Id == line.Product.Id && p.IsActive && p.Stock >= line.Quantity)
                    .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - line.Quantity));
                if (updated == 0)
                {
                    await transaction.RollbackAsync();
                    if (await FindOrderIdAsync(model.CheckoutKey) is int orderId)
                    {
                        return RedirectToOrder(orderId);
                    }
                    TempData["SepetUyari"] = $"{line.Product.Name} için yeterli stok kalmadı, siparişiniz oluşturulmadı.";
                    return RedirectToAction("Index", "Cart");
                }
            }

            if (model.Cart.Coupon != null && !await CouponHelper.UseAsync(_context, model.Cart.Coupon.Id, userId))
            {
                await transaction.RollbackAsync();
                if (await FindOrderIdAsync(model.CheckoutKey) is int orderId)
                {
                    return RedirectToOrder(orderId);
                }
                TempData["SepetUyari"] = "Kuponunuz artık kullanılamıyor, siparişiniz oluşturulmadı.";
                return RedirectToAction("Index", "Cart");
            }

            if (!PaymentSimulator.Pay(model.Card!.Value))
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", "Ödeme reddedildi, siparişiniz oluşturulmadı. Başka bir kartla tekrar deneyebilirsiniz.");
                return View(model);
            }

            var order = new Order
            {
                AppUserId = userId,
                CheckoutKey = model.CheckoutKey,
                PaymentType = PaymentSimulator.PaymentType,
                TotalPrice = model.Cart.Total,
                Discount = model.Cart.Discount,
                CouponId = model.Cart.Coupon?.Id,
                CouponCode = model.Cart.Coupon?.Code,
                FullName = model.FullName,
                Phone = model.Phone,
                City = model.City,
                District = model.District,
                Address = model.Address,
                Note = model.Note,
                Lines = model.Cart.Lines.Select(l => new OrderLine
                {
                    ProductId = l.Product.Id,
                    ProductName = l.Product.Name,
                    UnitPrice = l.Product.Price,
                    Quantity = l.Quantity
                }).ToList()
            };
            _context.Add(order);
            try
            {
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 }) // Aynı form aynı anda iki kez gönderildi
            {
                await transaction.RollbackAsync();
                return await FindOrderIdAsync(model.CheckoutKey) is int orderId ? RedirectToOrder(orderId) : RedirectToAction("Index", "Cart");
            }

            _email.Enqueue(EmailTemplates.OrderReceived(order, email, _email.GetLink(Request, Url.Action("Details", "Orders", new { id = order.Id })!)));
            TempData["Mesaj"] = "Siparişiniz alındı, teşekkür ederiz.";
            return RedirectToOrder(order.Id);
        }

        private Task<int?> FindOrderIdAsync(Guid checkoutKey)
        {
            int userId = AuthHelper.GetUserId(User);
            return _context.Orders.Where(o => o.AppUserId == userId && o.CheckoutKey == checkoutKey).Select(o => (int?)o.Id).FirstOrDefaultAsync();
        }

        private IActionResult RedirectToOrder(int orderId)
        {
            CartHelper.Save(HttpContext, []);
            CouponHelper.Save(HttpContext, null);
            return RedirectToAction("Details", "Orders", new { id = orderId });
        }

        private IActionResult RedirectToEmptyCart(CartViewModel cart)
        {
            if (cart.Warnings.Count > 0)
            {
                TempData["SepetUyari"] = string.Join(" ", cart.Warnings);
            }
            return RedirectToAction("Index", "Cart");
        }
    }
}
