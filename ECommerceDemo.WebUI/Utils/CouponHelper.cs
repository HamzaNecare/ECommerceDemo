using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Utils
{
    // Sepetteki kupon kodu çerezde tutulur; geçerli olup olmadığına ve indirime her seferinde veritabanından bakılır.
    public static class CouponHelper
    {
        private const string CookieName = "ECommerceDemo.Coupon";

        // "indirim10", "İNDİRİM10" ve " INDIRIM10 " aynı koddur.
        public static string Normalize(string? code)
        {
            return (code ?? "").Trim().Replace('ı', 'I').Replace('İ', 'I').ToUpperInvariant();
        }

        public static void Save(HttpContext httpContext, string? code)
        {
            if (string.IsNullOrEmpty(code))
            {
                httpContext.Response.Cookies.Delete(CookieName);
                return;
            }
            httpContext.Response.Cookies.Append(CookieName, code, new CookieOptions
            {
                HttpOnly = true,
                Secure = httpContext.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                IsEssential = true,
                Expires = DateTimeOffset.Now.AddDays(30)
            });
        }

        public static Task<Coupon?> FindAsync(DatabaseContext context, string code)
        {
            return context.Coupons.AsNoTracking().FirstOrDefaultAsync(c => c.Code == code);
        }

        // Çerezdeki kuponu sepete uygular. Kupon artık geçerli değilse indirim yapılmaz, nedeni sepette yazar.
        public static async Task ApplyAsync(HttpContext httpContext, DatabaseContext context, CartViewModel cart)
        {
            string code = Normalize(httpContext.Request.Cookies[CookieName]);
            if (code == "" || cart.Lines.Count == 0)
            {
                return;
            }

            var coupon = await FindAsync(context, code);
            cart.CouponError = await CheckAsync(context, coupon, cart.Subtotal, AuthHelper.GetUserId(httpContext.User));
            cart.CouponCode = code;
            if (cart.CouponError == null)
            {
                cart.Coupon = coupon;
                cart.Discount = GetDiscount(coupon!, cart.Subtotal);
            }
        }

        // Kupon kullanılabiliyorsa null, kullanılamıyorsa nedenini döner. Girişsiz ziyaretçide (userId 0) "daha önce kullandı mı" kontrolü ödemede yapılır.
        public static async Task<string?> CheckAsync(DatabaseContext context, Coupon? coupon, decimal subtotal, int userId)
        {
            if (coupon == null || !coupon.IsActive)
            {
                return "Bu kupon kodu geçerli değil.";
            }
            if (coupon.EndDate < DateTime.Today)
            {
                return "Bu kuponun süresi dolmuş.";
            }
            if (coupon.UsedCount >= coupon.UsageLimit)
            {
                return "Bu kuponun kullanım hakkı bitmiş.";
            }
            if (subtotal < coupon.MinTotal)
            {
                return $"Bu kupon {coupon.MinTotal.Value:c} ve üzeri alışverişte geçerli.";
            }
            if (userId != 0 && await IsUsedByAsync(context, coupon.Id, userId))
            {
                return "Bu kuponu daha önce kullandınız.";
            }
            return null;
        }

        // Kuponu kullanılmış sayar. Sipariş kaydıyla aynı transaction içinde çağrılır: güncelleme kupon satırını kilitler,
        // aynı anda gelen öbür sipariş bekler ve sınırı ya da üyenin önceki siparişini görür.
        public static async Task<bool> UseAsync(DatabaseContext context, int couponId, int userId)
        {
            int updated = await context.Coupons
                .Where(c => c.Id == couponId && c.IsActive && (c.EndDate == null || c.EndDate >= DateTime.Today) && (c.UsageLimit == null || c.UsedCount < c.UsageLimit))
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.UsedCount, c => c.UsedCount + 1));
            return updated > 0 && !await IsUsedByAsync(context, couponId, userId);
        }

        // Sipariş iptal edilince kullanım hakkı geri verilir.
        public static Task ReleaseAsync(DatabaseContext context, int couponId)
        {
            return context.Coupons.Where(c => c.Id == couponId && c.UsedCount > 0)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.UsedCount, c => c.UsedCount - 1));
        }

        // İndirim sepet tutarını aşmaz.
        public static decimal GetDiscount(Coupon coupon, decimal subtotal)
        {
            decimal discount = coupon.Type == CouponType.Percent
                ? Math.Round(subtotal * coupon.Value / 100, 2, MidpointRounding.AwayFromZero)
                : coupon.Value;
            return Math.Min(discount, subtotal);
        }

        private static Task<bool> IsUsedByAsync(DatabaseContext context, int couponId, int userId)
        {
            return context.Orders.AnyAsync(o => o.CouponId == couponId && o.AppUserId == userId && o.Status != OrderStatus.Cancelled);
        }
    }
}
