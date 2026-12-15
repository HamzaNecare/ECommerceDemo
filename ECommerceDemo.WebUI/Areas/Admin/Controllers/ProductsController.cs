using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerceDemo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        // Ana resim dışında bir ürüne eklenebilecek fotoğraf sayısı
        public const int MaxPhotos = 8;
        // Ana resim ve ek fotoğraflar birlikte yüklenebilsin (9 x 5 MB)
        private const long MaxRequestSize = 50 * 1024 * 1024;

        private readonly DatabaseContext _context;

        public ProductsController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: Admin/Products
        public async Task<IActionResult> Index()
        {
            var databaseContext = _context.Products.Include(p => p.Brand).Include(p => p.Category);
            return View(await databaseContext.ToListAsync());
        }

        // GET: Admin/Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            ViewData["Photos"] = await GetPhotosAsync(product.Id);
            return View(product);
        }

        // GET: Admin/Products/Create
        public async Task<IActionResult> Create()
        {
            await LoadFormDataAsync(null);
            return View();
        }

        // POST: Admin/Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(MaxRequestSize)]
        public async Task<IActionResult> Create(Product product, [ImageFile] IFormFile? Image, [ImageFile] List<IFormFile> photos)
        {
            CheckPhotoCount(photos.Count);
            if (ModelState.IsValid)
            {
                product.Image = await FileHelper.FileLoaderAsync(Image, "/Img/Products/");
                _context.Add(product);
                await AddPhotosAsync(product, photos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            await LoadFormDataAsync(product);
            return View(product);
        }

        // GET: Admin/Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            await LoadFormDataAsync(product);
            return View(product);
        }

        // POST: Admin/Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(MaxRequestSize)]
        public async Task<IActionResult> Edit(int id,Product product, [ImageFile] IFormFile? Image, [ImageFile] List<IFormFile> photos, List<int> deletePhotoIds, bool cbResmiSil = false)
        {
            if (id != product.Id || !ProductExists(id))
            {
                return NotFound();
            }

            var savedPhotos = await GetPhotosAsync(id);
            var deletedPhotos = savedPhotos.Where(p => deletePhotoIds.Contains(p.Id)).ToList();
            CheckPhotoCount(savedPhotos.Count - deletedPhotos.Count + photos.Count);
            if (ModelState.IsValid)
            {
                try
                {
                    if (cbResmiSil) product.Image = string.Empty;
                    if (Image is not null) product.Image = await FileHelper.FileLoaderAsync(Image, "/Img/Products/");
                    _context.Update(product);
                    _context.RemoveRange(deletedPhotos);
                    await AddPhotosAsync(product, photos);
                    await _context.SaveChangesAsync();
                    RemoveFiles(deletedPhotos);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            await LoadFormDataAsync(product);
            return View(product);
        }

        // GET: Admin/Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                // Fotoğraf kayıtları ve yorumlar ürünle birlikte veritabanından silinir.
                var photos = await GetPhotosAsync(id);
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                RemoveFiles(photos);
            }

            return RedirectToAction(nameof(Index));
        }

        // Ekleme ve düzenleme formundaki seçim kutuları ile kayıtlı fotoğraflar
        private async Task LoadFormDataAsync(Product? product)
        {
            ViewData["BrandId"] = new SelectList(_context.Brands, "Id", "Name", product?.BrandId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product?.CategoryId);
            ViewData["Photos"] = await GetPhotosAsync(product?.Id ?? 0);
        }

        private Task<List<ProductImage>> GetPhotosAsync(int productId)
        {
            return _context.ProductImages.AsNoTracking().Where(p => p.ProductId == productId).OrderBy(p => p.Id).ToListAsync();
        }

        private void CheckPhotoCount(int count)
        {
            if (count > MaxPhotos)
            {
                ModelState.AddModelError("photos", $"Bir ürüne ana resim dışında en fazla {MaxPhotos} fotoğraf eklenebilir!");
            }
        }

        private async Task AddPhotosAsync(Product product, List<IFormFile> photos)
        {
            foreach (var photo in photos.Where(p => p.Length > 0))
            {
                _context.Add(new ProductImage { Product = product, Image = await FileHelper.FileLoaderAsync(photo, "/Img/Products/") });
            }
        }

        private static void RemoveFiles(List<ProductImage> photos)
        {
            foreach (var photo in photos)
            {
                FileHelper.FileRemover(photo.Image, "/Img/Products/");
            }
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}
