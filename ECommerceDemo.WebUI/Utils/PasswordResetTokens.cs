using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace ECommerceDemo.Utils
{
    // Şifre sıfırlama bağlantısındaki imzalı kod. İçinde mevcut şifrenin izi bulunur; şifre değişince eski bağlantılar geçersiz olur.
    public class PasswordResetTokens
    {
        private static readonly TimeSpan Lifetime = TimeSpan.FromHours(1);

        private readonly ITimeLimitedDataProtector _protector;

        public PasswordResetTokens(IDataProtectionProvider provider)
        {
            _protector = provider.CreateProtector("SifreSifirlama").ToTimeLimitedDataProtector();
        }

        public string Create(AppUser user)
        {
            return _protector.Protect($"{user.Id}:{AuthHelper.GetPasswordStamp(user)}", Lifetime);
        }

        // Kod bozuk, süresi dolmuş veya daha önce kullanılmışsa null döner.
        public async Task<AppUser?> FindUserAsync(DatabaseContext context, string? token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return null;
            }

            string[] parts;
            try
            {
                parts = _protector.Unprotect(token).Split(':', 2);
            }
            catch (CryptographicException)
            {
                return null;
            }

            int userId = int.Parse(parts[0]);
            var user = await context.AppUsers.FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);
            return user != null && AuthHelper.GetPasswordStamp(user) == parts[1] ? user : null;
        }
    }
}
