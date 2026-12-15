using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Core.Entities
{
    // Ürün adı ve fiyatı sipariş anındaki hâliyle saklanır; ürün sonradan değişse veya silinse de sipariş bozulmaz.
    public class OrderLine : IEntity
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public int? ProductId { get; set; }
        public Product? Product { get; set; }
        [Display(Name = "Ürün")]
        public string ProductName { get; set; }
        [Display(Name = "Fiyat")]
        public decimal UnitPrice { get; set; }
        [Display(Name = "Adet")]
        public int Quantity { get; set; }
        public decimal Total => UnitPrice * Quantity;
    }
}
