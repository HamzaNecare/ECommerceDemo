namespace ECommerceDemo.Utils
{
    public class FileHelper
    {
        private const long MaxImageSize = 5 * 1024 * 1024;

        public static async Task<string> FileLoaderAsync(IFormFile? formFile, string filePath = "/Img/")
        {
            if (formFile == null || formFile.Length == 0)
            {
                return "";
            }

            // Kullanıcının verdiği dosya adı hiç kullanılmaz: ad rastgele üretilir, uzantı dosyanın içeriğinden belirlenir.
            string extension = GetImageExtension(formFile)
                ?? throw new InvalidOperationException("Yüklenen dosya geçerli bir resim değil.");
            string fileName = Guid.NewGuid().ToString("N") + extension;

            string fullPath = GetFullPath(fileName, filePath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!); // Img/Categories gibi klasörler depoda boş olduğu için olmayabilir
            using var stream = new FileStream(fullPath, FileMode.CreateNew);
            await formFile.CopyToAsync(stream);
            return fileName;
        }

        public static bool FileRemover(string fileName, string filePath = "/Img/")
        {
            string fullPath = GetFullPath(fileName, filePath);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return true;
            }
            return false;
        }

        // Dosya jpg, png, gif veya webp ise uzantısını, değilse ya da 5 MB'tan büyükse null döner.
        public static string? GetImageExtension(IFormFile formFile)
        {
            if (formFile.Length > MaxImageSize)
            {
                return null;
            }

            var header = new byte[12];
            using var stream = formFile.OpenReadStream();
            stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false);

            if (header.AsSpan().StartsWith(new byte[] { 0xFF, 0xD8, 0xFF })) return ".jpg";
            if (header.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A })) return ".png";
            if (header.AsSpan().StartsWith("GIF8"u8)) return ".gif";
            if (header.AsSpan().StartsWith("RIFF"u8) && header.AsSpan(8).StartsWith("WEBP"u8)) return ".webp";
            return null;
        }

        // Path.GetFileName, "../" ile wwwroot dışına çıkılmasını engeller.
        private static string GetFullPath(string fileName, string filePath)
        {
            return Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath.Trim('/'), Path.GetFileName(fileName));
        }
    }
}
