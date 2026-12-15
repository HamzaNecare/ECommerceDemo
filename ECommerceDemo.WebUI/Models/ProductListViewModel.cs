using ECommerceDemo.Core.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ECommerceDemo.Models
{
    public class ProductListViewModel
    {
        public string Title { get; set; } = "";
        public ProductFilter Filter { get; set; } = new();
        public List<Product> Products { get; set; } = [];
        public int TotalCount { get; set; }
        public int PageCount { get; set; }
        // Kategori sayfasında kategori, marka sayfasında marka sabittir; o seçim kutusu boş kalır ve gösterilmez.
        public List<SelectListItem> Categories { get; set; } = [];
        public List<SelectListItem> Brands { get; set; } = [];

        public bool HasFilter => Filter.Q != null || Filter.CategoryId != null || Filter.BrandId != null || Filter.MinPrice != null || Filter.MaxPrice != null;

        // Aynı seçimlerle başka bir sayfanın bağlantısı
        public string PageUrl(int pageNo)
        {
            var values = new Dictionary<string, string?>
            {
                ["q"] = Filter.Q,
                ["categoryId"] = Filter.CategoryId?.ToString(),
                ["brandId"] = Filter.BrandId?.ToString(),
                ["minPrice"] = Filter.MinPrice?.ToString(),
                ["maxPrice"] = Filter.MaxPrice?.ToString(),
                ["sort"] = Filter.Sort == ProductSort.Default ? null : Filter.Sort.ToString("d"),
                ["pageNo"] = pageNo.ToString()
            };
            return QueryString.Create(values.Where(v => v.Value != null)).ToString();
        }
    }
}
