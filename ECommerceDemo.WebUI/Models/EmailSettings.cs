namespace ECommerceDemo.Models
{
    // appsettings.json içindeki "Email" bölümü.
    // Host boşken e-posta gönderilmez, App_Data/Epostalar klasörüne dosya olarak yazılır (simülasyon).
    // Gerçek gönderim için Host, UserName, From ve SiteUrl doldurulur. Password dosyaya yazılmaz;
    // Email__Password ortam değişkeniyle veya "dotnet user-secrets" ile verilir.
    public class EmailSettings
    {
        public string? Host { get; set; }
        public int Port { get; set; } = 587;
        public bool EnableSsl { get; set; } = true;
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? From { get; set; }
        public string FromName { get; set; } = "ECommerceDemo";
        // E-postalardaki bağlantıların başı, örneğin https://www.siteadi.com
        public string? SiteUrl { get; set; }
    }
}
