using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Models;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Controllers
{
    public class ProductsController : Controller
    {
        private readonly DatabaseContext _context;

        public ProductsController(DatabaseContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(ProductFilter filter)
        {
            return View(await ProductListHelper.LoadAsync(_context, filter, "Ürünlerimiz"));
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            var model = await LoadDetailsAsync(id);
            return model == null ? NotFound() : View(model);
        }

        // POST: Products/Details/5 (yorum gönderme)
        // Adres ürün sayfasıyla aynıdır: oturumu kapanmış üye girişten sonra yine ürüne döner.
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Details(int id, [Bind(Prefix = "ReviewForm")] ReviewFormViewModel form)
        {
            var model = await LoadDetailsAsync(id);
            if (model == null)
            {
                return NotFound();
            }
            if (!model.CanReview)
            {
                return RedirectToAction(nameof(Details), new { id }); // Sayfada nedeni yazıyor
            }
            if (!ModelState.IsValid)
            {
                model.ReviewForm = form;
                return View(model);
            }

            var review = model.MyReview ?? new ProductReview { ProductId = id, AppUserId = AuthHelper.GetUserId(User) };
            review.Rating = form.Rating!.Value;
            review.Comment = form.Comment.Trim();
            review.CreateDate = DateTime.Now;
            review.IsApproved = false; // Değişen yorum da yeniden onaylanır
            _context.Update(review); // Id'si olmayan yeni yorumu ekler, olanı günceller
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                // Düğmeye iki kez basıldı, yorum zaten kaydedildi
            }

            TempData["YorumMesaj"] = "Yorumunuz alındı, onaylandıktan sonra yayınlanacak.";
            return Redirect(Url.Action(nameof(Details), new { id }) + "#yorumlar");
        }

        private async Task<ProductDetailViewModel?> LoadDetailsAsync(int? id)
        {
            var product = await _context.Products.AsNoTracking()
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id && m.IsActive);
            if (product == null)
            {
                return null;
            }

            var model = new ProductDetailViewModel
            {
                Product = product,
                Images = await _context.ProductImages.Where(i => i.ProductId == id).OrderBy(i => i.Id).Select(i => i.Image).ToListAsync(),
                RelatedProducts = await _context.Products.AsNoTracking()
                    .Where(p => p.IsActive && p.CategoryId == product.CategoryId && p.Id != product.Id).OrderBy(p => p.OrderNo).ToListAsync(),
                Reviews = await _context.ProductReviews.Where(r => r.ProductId == id && r.IsApproved)
                    .OrderByDescending(r => r.CreateDate)
                    .Select(r => new ReviewViewModel { Name = r.AppUser!.Name, Surname = r.AppUser.Surname, Rating = r.Rating, Comment = r.Comment, CreateDate = r.CreateDate })
                    .ToListAsync()
            };
            if (!string.IsNullOrEmpty(product.Image))
            {
                model.Images.Insert(0, product.Image);
            }

            int userId = AuthHelper.GetUserId(User);
            if (userId != 0)
            {
                model.CanReview = await _context.OrderLines
                    .AnyAsync(l => l.ProductId == id && l.Order!.AppUserId == userId && l.Order.Status != OrderStatus.Cancelled);
                model.MyReview = await _context.ProductReviews.AsNoTracking().FirstOrDefaultAsync(r => r.ProductId == id && r.AppUserId == userId);
                if (model.MyReview != null)
                {
                    model.ReviewForm = new ReviewFormViewModel { Rating = model.MyReview.Rating, Comment = model.MyReview.Comment };
                }
            }
            return model;
        }
    }
}
