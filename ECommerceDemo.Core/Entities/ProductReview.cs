using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Core.Entities
{
    // Ürünü satın alan üyenin yorumu. Admin onaylayana kadar sitede görünmez.
    public class ProductReview : IEntity
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        [Display(Name = "Ürün")]
        public Product? Product { get; set; }
        public int AppUserId { get; set; }
        [Display(Name = "Üye")]
        public AppUser? AppUser { get; set; }
        [Display(Name = "Puan")]
        public int Rating { get; set; }
        [Display(Name = "Yorum")]
        public string Comment { get; set; }
        [Display(Name = "Yayında ?")]
        public bool IsApproved { get; set; }
        // Üye yorumunu değiştirince bu da yenilenir.
        [Display(Name = "Tarih")]
        public DateTime CreateDate { get; set; } = DateTime.Now;
    }
}
