using ECommerceDemo.Data;
using ECommerceDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.ViewComponents
{
    // Alt menüdeki marka ve kategori bağlantıları: satışta ürünü olan ilk 5 marka ve ilk 5 kategori
    public class FooterLinks : ViewComponent
    {
        private const int LinkCount = 5;

        private readonly DatabaseContext _context;

        public FooterLinks(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var products = _context.Products.Where(p => p.IsActive);
            return View(new FooterLinksViewModel
            {
                Brands = await _context.Brands.AsNoTracking()
                    .Where(b => b.IsActive && products.Any(p => p.BrandId == b.Id))
                    .OrderBy(b => b.OrderNo).ThenBy(b => b.Id).Take(LinkCount).ToListAsync(),
                Categories = await _context.Categories.AsNoTracking()
                    .Where(c => c.IsActive && products.Any(p => p.CategoryId == c.Id || (p.Category!.ParentId == c.Id && p.Category.IsActive)))
                    .OrderBy(c => c.OrderNo).ThenBy(c => c.Id).Take(LinkCount).ToListAsync()
            });
        }
    }
}
