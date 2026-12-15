using ECommerceDemo.Core.Entities;

namespace ECommerceDemo.Models
{
    public class ProductDetailViewModel
    {
        public Product Product { get; set; }
        // Ana resim ve ek fotoğraflar
        public List<string> Images { get; set; } = [];
        public IEnumerable<Product> RelatedProducts { get; set; } = [];

        // Onaylanmış yorumlar
        public List<ReviewViewModel> Reviews { get; set; } = [];
        public double AverageRating => Reviews.Count == 0 ? 0 : Reviews.Average(r => r.Rating);

        // Yalnızca ürünü satın almış üye yorum yazabilir.
        public bool CanReview { get; set; }
        // Giriş yapan üyenin daha önce yazdığı yorum
        public ProductReview? MyReview { get; set; }
        public ReviewFormViewModel ReviewForm { get; set; } = new();
    }
}
