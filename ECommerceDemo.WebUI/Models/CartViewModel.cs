using ECommerceDemo.Core.Entities;

namespace ECommerceDemo.Models
{
    public class CartViewModel
    {
        public List<CartLineViewModel> Lines { get; set; } = [];
        public List<string> Warnings { get; set; } = [];

        // Müşterinin girdiği kupon kodu. Kullanılamıyorsa Coupon boştur ve nedeni CouponError'da yazar.
        public string? CouponCode { get; set; }
        public string? CouponError { get; set; }
        public Coupon? Coupon { get; set; }

        public decimal Subtotal => Lines.Sum(l => l.Total);
        public decimal Discount { get; set; }
        public decimal Total => Subtotal - Discount;
    }

    public class CartLineViewModel
    {
        public required Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal Total => Product.Price * Quantity;
    }
}
