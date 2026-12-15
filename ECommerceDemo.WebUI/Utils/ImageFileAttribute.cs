using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Utils
{
    // Controller'daki IFormFile veya List<IFormFile> parametresine yazılır; geçersiz dosyada formda hata mesajı gösterir.
    [AttributeUsage(AttributeTargets.Parameter)]
    public class ImageFileAttribute : ValidationAttribute
    {
        public ImageFileAttribute() : base("Lütfen en fazla 5 MB boyutunda bir jpg, png, gif veya webp resmi seçin!")
        {
        }

        public override bool IsValid(object? value)
        {
            var files = value is IFormFile single ? [single] : value as IEnumerable<IFormFile> ?? [];
            return files.All(f => f.Length == 0 || FileHelper.GetImageExtension(f) != null);
        }
    }
}
