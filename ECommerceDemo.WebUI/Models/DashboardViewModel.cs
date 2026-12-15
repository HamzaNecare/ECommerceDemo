using ECommerceDemo.Core.Entities;

namespace ECommerceDemo.Models
{
    // Admin ana ekranı. İptal ve iade edilen siparişler sayılara ve ciroya girmez.
    public class DashboardViewModel
    {
        public int PreparingCount { get; set; }
        public int MonthOrderCount { get; set; }
        public int TotalOrderCount { get; set; }
        public decimal MonthRevenue { get; set; }
        public decimal TotalRevenue { get; set; }
        // Ödemesi simülasyonla yapılmış, yani gerçekte para alınmamış siparişler
        public int TestOrderCount { get; set; }
        public int ReturnRequestCount { get; set; }
        public int PendingReviewCount { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
        public List<Order> LastOrders { get; set; } = [];
        public List<Product> LowStockProducts { get; set; } = [];
        public List<DailyRevenue> Days { get; set; } = [];

        // Grafiğin çizgi aralığı: en yüksek günü en çok 4-5 yuvarlak çizgiye böler.
        public decimal ChartStep
        {
            get
            {
                decimal raw = Math.Max(1, Days.Max(d => d.Revenue) / 4);
                decimal unit = (decimal)Math.Pow(10, Math.Floor(Math.Log10((double)raw)));
                return new[] { 1, 2, 5, 10 }.Select(m => m * unit).First(s => s >= raw);
            }
        }

        public decimal ChartMax => Math.Max(1, Math.Ceiling(Days.Max(d => d.Revenue) / ChartStep)) * ChartStep;
    }

    public class DailyRevenue
    {
        public DateTime Date { get; set; }
        public int OrderCount { get; set; }
        public decimal Revenue { get; set; }
    }
}
