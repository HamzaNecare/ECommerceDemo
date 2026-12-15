using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Utils
{
    // Sepet çerezde "ürünId.adet_ürünId.adet" biçiminde tutulur. Fiyat ve stok çerezde yoktur, her zaman veritabanından okunur.
    public class CartHelper
    {
        public const int MaxLines = 50;
        private const int MaxQuantity = 999;
        private const string CookieName = "ECommerceDemo.Cart";

        public static Dictionary<int, int> Read(HttpContext httpContext)
        {
            if (httpContext.Items[CookieName] is Dictionary<int, int> current)
            {
                return current;
            }

            var cart = new Dictionary<int, int>();
            var parts = (httpContext.Request.Cookies[CookieName] ?? "").Split('_', StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts.Take(MaxLines))
            {
                var pair = part.Split('.');
                if (pair.Length == 2 && int.TryParse(pair[0], out int productId) && int.TryParse(pair[1], out int quantity) && quantity > 0)
                {
                    cart[productId] = Math.Min(quantity, MaxQuantity);
                }
            }
            httpContext.Items[CookieName] = cart;
            return cart;
        }

        public static void Save(HttpContext httpContext, Dictionary<int, int> cart)
        {
            httpContext.Items[CookieName] = cart;
            if (cart.Count == 0)
            {
                httpContext.Response.Cookies.Delete(CookieName);
                return;
            }
            httpContext.Response.Cookies.Append(CookieName, string.Join('_', cart.Select(c => $"{c.Key}.{c.Value}")), new CookieOptions
            {
                HttpOnly = true,
                Secure = httpContext.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                IsEssential = true,
                Expires = DateTimeOffset.Now.AddDays(30)
            });
        }

        // Sepetteki ürünleri güncel fiyat ve stokla getirir, artık alınamayanları sepetten çıkarır.
        public static async Task<CartViewModel> LoadAsync(HttpContext httpContext, DatabaseContext context)
        {
            var cart = Read(httpContext);
            var ids = cart.Keys.ToList();
            var products = await context.Products.AsNoTracking()
                .Where(p => p.IsActive && ids.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            // Ürün sepete eklendikten sonra satıştan kalkmış veya stoğu azalmış olabilir.
            var model = new CartViewModel();
            foreach (var id in ids)
            {
                if (!products.TryGetValue(id, out var product))
                {
                    cart.Remove(id);
                    model.Warnings.Add("Artık satışta olmayan bir ürün sepetinizden çıkarıldı.");
                    continue;
                }

                int limit = GetLimit(product);
                if (limit == 0)
                {
                    cart.Remove(id);
                    model.Warnings.Add($"{product.Name} tükendiği için sepetinizden çıkarıldı.");
                    continue;
                }
                if (cart[id] > limit)
                {
                    cart[id] = limit;
                    model.Warnings.Add($"{product.Name} için en fazla {limit} adet alınabiliyor, sepetiniz güncellendi.");
                }
                model.Lines.Add(new CartLineViewModel { Product = product, Quantity = cart[id] });
            }

            if (model.Warnings.Count > 0)
            {
                Save(httpContext, cart);
            }
            await CouponHelper.ApplyAsync(httpContext, context, model);
            return model;
        }

        // Menüdeki sepet simgesinde gösterilen toplam adet
        public static int GetCount(HttpContext httpContext)
        {
            return Read(httpContext).Values.Sum();
        }

        // Bir üründen sepete en fazla kaç adet konabilir
        public static int GetLimit(Product product)
        {
            return Math.Clamp(product.Stock, 0, MaxQuantity);
        }
    }
}
