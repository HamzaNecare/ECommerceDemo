using ECommerceDemo.Data;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Controllers
{
    public class CartController : Controller
    {
        private readonly DatabaseContext _context;

        public CartController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: Cart
        public async Task<IActionResult> Index()
        {
            return View(await CartHelper.LoadAsync(HttpContext, _context));
        }

        // POST: Cart/Add/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int id, int quantity = 1, string? returnUrl = null)
        {
            var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
            if (product == null)
            {
                return NotFound();
            }

            var cart = CartHelper.Read(HttpContext);
            int limit = CartHelper.GetLimit(product);
            int current = cart.GetValueOrDefault(id);

            if (!ModelState.IsValid || quantity < 1)
            {
                TempData["SepetUyari"] = "Geçerli bir adet girin!";
            }
            else if (limit == 0)
            {
                TempData["SepetUyari"] = $"{product.Name} şu an stokta yok.";
            }
            else if (current == 0 && cart.Count >= CartHelper.MaxLines)
            {
                TempData["SepetUyari"] = $"Sepete en fazla {CartHelper.MaxLines} farklı ürün eklenebilir.";
            }
            else
            {
                cart[id] = Math.Min(current + Math.Min(quantity, limit), limit);
                CartHelper.Save(HttpContext, cart);
                if (current + (long)quantity > limit)
                {
                    TempData["SepetUyari"] = $"{product.Name} için en fazla {limit} adet alınabiliyor, sepetinizde {limit} adet var.";
                }
                else
                {
                    TempData["SepetMesaj"] = $"{product.Name} sepete eklendi.";
                }
            }

            return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction(nameof(Index));
        }

        // POST: Cart/Update/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int id, int quantity)
        {
            if (!ModelState.IsValid || quantity < 1)
            {
                TempData["SepetUyari"] = "Geçerli bir adet girin!";
                return RedirectToAction(nameof(Index));
            }

            var cart = CartHelper.Read(HttpContext);
            if (cart.ContainsKey(id))
            {
                cart[id] = quantity; // Stok sınırı sepet yüklenirken uygulanır
                CartHelper.Save(HttpContext, cart);
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Cart/ApplyCoupon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyCoupon(string? code)
        {
            var cart = await CartHelper.LoadAsync(HttpContext, _context);
            code = CouponHelper.Normalize(code);
            string? error = await CouponHelper.CheckAsync(_context, await CouponHelper.FindAsync(_context, code), cart.Subtotal, AuthHelper.GetUserId(User));
            if (error == null)
            {
                CouponHelper.Save(HttpContext, code);
            }
            TempData["KuponUyari"] = error;
            return Redirect(Url.Action(nameof(Index)) + "#kupon");
        }

        // POST: Cart/RemoveCoupon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveCoupon()
        {
            CouponHelper.Save(HttpContext, null);
            return Redirect(Url.Action(nameof(Index)) + "#kupon");
        }

        // POST: Cart/Remove/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var cart = CartHelper.Read(HttpContext);
            if (cart.Remove(id))
            {
                CartHelper.Save(HttpContext, cart);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
