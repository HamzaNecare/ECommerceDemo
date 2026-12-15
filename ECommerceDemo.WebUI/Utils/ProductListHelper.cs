using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Utils
{
    public static class ProductListHelper
    {
        public const int PageSize = 12;

        // Ürünler, kategori ve marka sayfalarının ortak listesi. categoryId/brandId verilirse liste o kategori/markayla sınırlanır.
        public static async Task<ProductListViewModel> LoadAsync(DatabaseContext context, ProductFilter filter, string title, int? categoryId = null, int? brandId = null)
        {
            var model = new ProductListViewModel { Title = title, Filter = filter };
            var products = context.Products.AsNoTracking().Where(p => p.IsActive);
            if (categoryId != null)
            {
                products = InCategory(products, categoryId.Value);
            }
            if (brandId != null)
            {
                products = products.Where(p => p.BrandId == brandId);
            }

            // Seçim kutularında yalnızca bu sayfada ürünü olan kategori ve markalar çıkar.
            if (categoryId == null)
            {
                var scope = products;
                model.Categories = ToOptions(await context.Categories.AsNoTracking()
                    .Where(c => c.IsActive && scope.Any(p => p.CategoryId == c.Id || (p.Category!.ParentId == c.Id && p.Category.IsActive)))
                    .OrderBy(c => c.OrderNo).ThenBy(c => c.Id).ToListAsync());
            }
            if (brandId == null)
            {
                var scope = products;
                model.Brands = await context.Brands.AsNoTracking()
                    .Where(b => b.IsActive && scope.Any(p => p.BrandId == b.Id))
                    .OrderBy(b => b.OrderNo).ThenBy(b => b.Id)
                    .Select(b => new SelectListItem(b.Name, b.Id.ToString())).ToListAsync();
            }

            // Listede olmayan kategori/marka ve ters yazılmış fiyat aralığı düzeltilir.
            filter.CategoryId = model.Categories.Any(c => c.Value == filter.CategoryId.ToString()) ? filter.CategoryId : null;
            filter.BrandId = model.Brands.Any(b => b.Value == filter.BrandId.ToString()) ? filter.BrandId : null;
            if (filter.MinPrice > filter.MaxPrice)
            {
                (filter.MinPrice, filter.MaxPrice) = (filter.MaxPrice, filter.MinPrice);
            }
            filter.Q = string.IsNullOrWhiteSpace(filter.Q) ? null : filter.Q.Trim();
            if (filter.Q?.Length > 100)
            {
                filter.Q = filter.Q[..100];
            }

            products = Search(products, filter.Q);
            if (filter.CategoryId != null)
            {
                products = InCategory(products, filter.CategoryId.Value);
            }
            if (filter.BrandId != null)
            {
                products = products.Where(p => p.BrandId == filter.BrandId);
            }
            if (filter.MinPrice != null)
            {
                products = products.Where(p => p.Price >= filter.MinPrice);
            }
            if (filter.MaxPrice != null)
            {
                products = products.Where(p => p.Price <= filter.MaxPrice);
            }

            model.TotalCount = await products.CountAsync();
            model.PageCount = Math.Max(1, (int)Math.Ceiling(model.TotalCount / (double)PageSize));
            filter.PageNo = Math.Clamp(filter.PageNo, 1, model.PageCount);

            // Sona Id eklenir; sırası veya fiyatı aynı olan ürünler sayfalar arasında yer değiştirmez.
            var sorted = filter.Sort switch
            {
                ProductSort.PriceAsc => products.OrderBy(p => p.Price).ThenBy(p => p.Id),
                ProductSort.PriceDesc => products.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
                _ => products.OrderBy(p => p.OrderNo).ThenBy(p => p.Id)
            };
            model.Products = await sorted.Skip((filter.PageNo - 1) * PageSize).Take(PageSize).ToListAsync();
            return model;
        }

        // Ana kategori seçilince alt kategorilerin ürünleri de gelir.
        private static IQueryable<Product> InCategory(IQueryable<Product> products, int categoryId)
        {
            return products.Where(p => p.CategoryId == categoryId || (p.Category!.ParentId == categoryId && p.Category.IsActive));
        }

        // Her kelime ürün, marka veya kategori adında geçmeli ya da ürün koduna eşit olmalı.
        // Büyük/küçük harf ve Türkçe karakter farkı önemsizdir: "kulaklik" yazan "Kulaklık" ürününü bulur.
        private static IQueryable<Product> Search(IQueryable<Product> products, string? text)
        {
            foreach (var item in (text ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Distinct().Take(10))
            {
                string word = item.Replace('ı', 'i');
                products = products.Where(p => p.ProductCode == item
                    || EF.Functions.Collate((p.Name + " " + p.Brand!.Name + " " + p.Category!.Name).Replace("ı", "i"), "Latin1_General_CI_AI").Contains(word));
            }
            return products;
        }

        // Alt kategoriler kendi ana kategorisinin altında sıralanır.
        private static List<SelectListItem> ToOptions(List<Category> categories)
        {
            var options = new List<SelectListItem>();
            foreach (var parent in categories.Where(c => categories.All(x => x.Id != c.ParentId)))
            {
                options.Add(new SelectListItem(parent.Name, parent.Id.ToString()));
                options.AddRange(categories.Where(c => c.ParentId == parent.Id).Select(c => new SelectListItem("— " + c.Name, c.Id.ToString())));
            }
            return options;
        }
    }
}
