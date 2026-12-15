using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerceDemo.Utils
{
    public class AuthHelper
    {
        private const string PasswordClaim = "PasswordStamp";

        public static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }

        public static int GetUserId(ClaimsPrincipal? principal)
        {
            _ = int.TryParse(principal?.FindFirstValue(ClaimTypes.NameIdentifier), out int userId);
            return userId;
        }

        // Hem müşteri hem admin girişi bu metodu kullanır; "Admin" rolü yalnızca adminlere verilir.
        public static Task SignInAsync(HttpContext httpContext, AppUser user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, $"{user.Name} {user.Surname}"),
                new(PasswordClaim, GetPasswordStamp(user))
            };
            if (user.IsAdmin)
            {
                claims.Add(new(ClaimTypes.Role, "Admin"));
            }
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return httpContext.SignInAsync(new ClaimsPrincipal(identity));
        }

        // Silinen, pasif yapılan, adminliği alınan veya şifresi değişen kullanıcının açık oturumu geçersizdir.
        public static async Task<bool> IsSessionValidAsync(DatabaseContext context, ClaimsPrincipal? principal)
        {
            int userId = GetUserId(principal);
            var user = await context.AppUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);
            return user != null
                && principal!.FindFirstValue(PasswordClaim) == GetPasswordStamp(user)
                && (user.IsAdmin || !principal!.IsInRole("Admin"));
        }

        // Hash'in son birkaç karakteri: şifre değişince bu da değişir.
        public static string GetPasswordStamp(AppUser user)
        {
            return user.Password[^12..];
        }
    }
}
