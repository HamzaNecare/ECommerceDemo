using ECommerceDemo.Data;
using ECommerceDemo.Models;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly DatabaseContext _context;

        public CategoriesController(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? id, ProductFilter filter)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories.AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id && m.IsActive);
            if (category == null)
            {
                return NotFound();
            }

            return View(await ProductListHelper.LoadAsync(_context, filter, category.Name, categoryId: category.Id));
        }
    }
}
