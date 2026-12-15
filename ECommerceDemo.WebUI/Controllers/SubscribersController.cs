using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Controllers
{
    public class SubscribersController : Controller
    {
        private readonly DatabaseContext _context;

        public SubscribersController(DatabaseContext context)
        {
            _context = context;
        }

        // POST: Subscribers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Email")] Subscriber subscriber, string? returnUrl)
        {
            if (ModelState.IsValid)
            {
                subscriber.Email = AuthHelper.NormalizeEmail(subscriber.Email);
                _context.Add(subscriber);
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
                {
                    // Adres zaten kayıtlı. Başkasının abone olup olmadığı anlaşılmasın diye aynı mesaj gösterilir.
                }
                TempData["BultenMesaj"] = "Aboneliğiniz alındı, teşekkür ederiz.";
            }
            else
            {
                TempData["BultenUyari"] = ModelState[nameof(subscriber.Email)]?.Errors.FirstOrDefault()?.ErrorMessage ?? "Geçerli bir email adresi girin!";
            }

            // Ziyaretçi bulunduğu sayfaya, alt menüdeki abonelik kutusuna döner.
            return Redirect((Url.IsLocalUrl(returnUrl) ? returnUrl : "/") + "#bulten");
        }
    }
}
