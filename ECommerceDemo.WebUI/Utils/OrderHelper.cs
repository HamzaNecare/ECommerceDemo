using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Utils
{
    public static class OrderHelper
    {
        public const int ReturnDays = 14;

        // Admin'in elle seçebildiği durumlar. İade durumları yalnızca müşterinin isteği ve admin'in cevabıyla değişir.
        public static readonly OrderStatus[] ManualStatuses = [OrderStatus.Preparing, OrderStatus.Shipped, OrderStatus.Delivered, OrderStatus.Cancelled];

        // İptal veya iade edilmemiş, iade cevabı da beklemeyen siparişler
        public static readonly OrderStatus[] OpenStatuses = [OrderStatus.Preparing, OrderStatus.Shipped, OrderStatus.Delivered];

        public static bool CanCancel(Order order)
        {
            return order.Status == OrderStatus.Preparing;
        }

        // Bir sipariş için bir kez iade istenebilir.
        public static bool CanReturn(Order order)
        {
            return order.Status == OrderStatus.Delivered && order.ReturnReason == null && DateTime.Today <= GetReturnDeadline(order);
        }

        public static DateTime GetReturnDeadline(Order order)
        {
            return (order.StatusDate ?? order.CreateDate).Date.AddDays(ReturnDays);
        }

        public static string GetBadge(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Shipped => "text-bg-primary",
                OrderStatus.Delivered => "text-bg-success",
                OrderStatus.Cancelled => "text-bg-danger",
                OrderStatus.ReturnRequested => "text-bg-warning",
                OrderStatus.Returned => "text-bg-dark",
                _ => "text-bg-secondary"
            };
        }

        // Sipariş "from" durumlarından birindeyse durumunu değiştirir, değilse null döner. İptal ve iadede ürünler stoğa geri eklenir, iptalde kupon hakkı da geri verilir.
        // Durum tek sorguda kontrol edilip değiştiği için aynı anda gelen iki istek stoğu iki kez artıramaz.
        public static async Task<Order?> ChangeStatusAsync(DatabaseContext context, int id, OrderStatus[] from, OrderStatus to, Action<Order>? update = null)
        {
            var now = DateTime.Now;
            await using var transaction = await context.Database.BeginTransactionAsync();
            int updated = await context.Orders.Where(o => o.Id == id && from.Contains(o.Status))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(o => o.StatusDate, o => o.Status == to ? o.StatusDate : now)
                    .SetProperty(o => o.Status, to));
            if (updated == 0)
            {
                return null;
            }

            var order = await context.Orders.Include(o => o.AppUser).Include(o => o.Lines).FirstAsync(o => o.Id == id);
            update?.Invoke(order);
            await context.SaveChangesAsync();

            if (to is OrderStatus.Cancelled or OrderStatus.Returned)
            {
                foreach (var line in order.Lines.Where(l => l.ProductId != null).OrderBy(l => l.ProductId))
                {
                    await context.Products.Where(p => p.Id == line.ProductId)
                        .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock + line.Quantity));
                }
            }
            if (to == OrderStatus.Cancelled && order.CouponId != null)
            {
                await CouponHelper.ReleaseAsync(context, order.CouponId.Value);
            }
            await transaction.CommitAsync();
            return order;
        }
    }
}
