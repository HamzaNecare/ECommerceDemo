using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Utils
{
    public class PasswordHelper
    {
        private static readonly PasswordHasher<AppUser> _hasher = new();

        public static string Hash(string password)
        {
            return _hasher.HashPassword(null!, password);
        }

        public static bool Verify(string storedHash, string password)
        {
            return IsHashed(storedHash)
                && _hasher.VerifyHashedPassword(null!, storedHash, password) != PasswordVerificationResult.Failed;
        }

        // Hash'lenmeden kaydedilmiş eski şifreleri (seed'deki admin dahil) hash'e çevirir.
        public static async Task<int> HashPlainTextPasswordsAsync(DatabaseContext context)
        {
            var users = (await context.AppUsers.ToListAsync()).Where(u => !IsHashed(u.Password)).ToList();
            foreach (var user in users)
            {
                user.Password = Hash(user.Password);
            }
            await context.SaveChangesAsync();
            return users.Count;
        }

        // PasswordHasher çıktısı 61 byte'tır ve 0x01 sürüm byte'ı ile başlar.
        private static bool IsHashed(string value)
        {
            var bytes = new byte[61];
            return value.Length == 84
                && Convert.TryFromBase64String(value, bytes, out int written)
                && written == 61
                && bytes[0] == 0x01;
        }
    }
}
