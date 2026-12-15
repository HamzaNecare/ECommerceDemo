using ECommerceDemo.Data;
using ECommerceDemo.Models;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.ViewComponents
{
    // Ürün kartındaki ve ürün sayfasındaki kalp düğmesi
    public class FavoriteButton : ViewComponent
    {
        private const string ItemsKey = "ECommerceDemo.Favorites";

        private readonly DatabaseContext _context;

        public FavoriteButton(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int productId)
        {
            return View(new FavoriteButtonViewModel { ProductId = productId, IsFavorite = (await GetFavoritesAsync()).Contains(productId) });
        }

        // Sayfada kaç ürün olursa olsun favoriler veritabanından bir kez okunur.
        private async Task<HashSet<int>> GetFavoritesAsync()
        {
            if (HttpContext.Items[ItemsKey] is HashSet<int> favorites)
            {
                return favorites;
            }

            int userId = AuthHelper.GetUserId(HttpContext.User);
            favorites = userId == 0 ? [] : await _context.Favorites.Where(f => f.AppUserId == userId).Select(f => f.ProductId).ToHashSetAsync();
            HttpContext.Items[ItemsKey] = favorites;
            return favorites;
        }
    }
}
