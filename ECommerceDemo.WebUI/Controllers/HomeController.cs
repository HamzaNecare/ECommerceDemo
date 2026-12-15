using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using ECommerceDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ECommerceDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly DatabaseContext _context;

        public HomeController(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomePageViewModel()
            {
                Sliders = await _context.Sliders.ToListAsync(),
                News = await _context.News.Where(n => n.IsActive).ToListAsync(),
                Products = await _context.Products.Where(p => p.IsActive && p.IsHome).OrderBy(p => p.OrderNo).ToListAsync()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult ContactUs()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ContactUs([Bind("Name,Surname,Email,Phone,Message")] Contact contact)
        {
            if (!ModelState.IsValid)
            {
                return View(contact);
            }

            _context.Add(contact);
            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Mesajınız bize ulaştı, teşekkür ederiz.";
            return RedirectToAction(nameof(ContactUs));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
