using ECommerceDemo.Data;
using ECommerceDemo.Models;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Controllers
{
    public class BrandsController : Controller
    {
        private readonly DatabaseContext _context;

        public BrandsController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: Brands
        public async Task<IActionResult> Index()
        {
            return View(await _context.Brands.AsNoTracking().Where(b => b.IsActive)
                .OrderBy(b => b.OrderNo).ThenBy(b => b.Id).ToListAsync());
        }

        // GET: Brands/Details/5
        public async Task<IActionResult> Details(int? id, ProductFilter filter)
        {
            var brand = await _context.Brands.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id && b.IsActive);
            if (brand == null)
            {
                return NotFound();
            }
            return View(await ProductListHelper.LoadAsync(_context, filter, brand.Name, brandId: brand.Id));
        }
    }
}
