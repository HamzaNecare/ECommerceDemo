using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Models
{
    public enum ProductSort
    {
        [Display(Name = "Önerilen")]
        Default = 0,
        [Display(Name = "Fiyat: Düşükten Yükseğe")]
        PriceAsc = 1,
        [Display(Name = "Fiyat: Yüksekten Düşüğe")]
        PriceDesc = 2
    }

    // Ürün listesinin adres satırındaki seçimleri (?q=...&brandId=...)
    public class ProductFilter
    {
        public string? Q { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public int? MinPrice { get; set; }
        public int? MaxPrice { get; set; }
        public ProductSort Sort { get; set; }
        public int PageNo { get; set; } = 1;
    }
}
