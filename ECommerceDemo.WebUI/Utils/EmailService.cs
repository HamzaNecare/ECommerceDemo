using ECommerceDemo.Models;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Threading.Channels;

namespace ECommerceDemo.Utils
{
    public record EmailMessage(string To, string Subject, string Html);

    // E-postaları arka planda sırayla gönderir; posta sunucusu yavaş veya kapalıyken site beklemez, sipariş etkilenmez.
    public class EmailService : BackgroundService
    {
        private readonly Channel<EmailMessage> _queue = Channel.CreateUnbounded<EmailMessage>();
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> settings, IWebHostEnvironment environment, ILogger<EmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
            SimulationFolder = Path.Combine(environment.ContentRootPath, "App_Data", "Epostalar");

            // Adres istekten alınsaydı, sahte bir adresle sıfırlama isteyen biri başkasının bağlantısını kendi sitesine yönlendirebilirdi.
            if (!IsSimulated && (string.IsNullOrWhiteSpace(_settings.SiteUrl) || string.IsNullOrWhiteSpace(_settings.From)))
            {
                throw new InvalidOperationException("E-posta göndermek için Email:SiteUrl ve Email:From ayarları da doldurulmalı.");
            }
        }

        public bool IsSimulated => string.IsNullOrWhiteSpace(_settings.Host);

        public string SimulationFolder { get; }

        public void Enqueue(EmailMessage message)
        {
            _queue.Writer.TryWrite(message);
        }

        // path: "/Orders/Details/5" gibi site içi adres
        public string GetLink(HttpRequest request, string path)
        {
            string site = string.IsNullOrWhiteSpace(_settings.SiteUrl) ? $"{request.Scheme}://{request.Host}" : _settings.SiteUrl.TrimEnd('/');
            return site + path;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (IsSimulated)
            {
                _logger.LogWarning("E-posta sunucusu ayarlanmadı; e-postalar gönderilmez, {Folder} klasörüne yazılır.", SimulationFolder);
            }

            await foreach (var message in _queue.Reader.ReadAllAsync(CancellationToken.None))
            {
                try
                {
                    await (IsSimulated ? WriteToFileAsync(message) : SendAsync(message));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "E-posta gönderilemedi. Konu: {Subject}", message.Subject);
                }
            }
        }

        // Uygulama kapanırken sırada bekleyen e-postalar da gönderilir.
        public override Task StopAsync(CancellationToken cancellationToken)
        {
            _queue.Writer.TryComplete();
            return base.StopAsync(cancellationToken);
        }

        private async Task SendAsync(EmailMessage message)
        {
            using var client = new SmtpClient(_settings.Host, _settings.Port) { EnableSsl = _settings.EnableSsl };
            if (!string.IsNullOrEmpty(_settings.UserName))
            {
                client.Credentials = new NetworkCredential(_settings.UserName, _settings.Password);
            }
            using var mail = new MailMessage(new MailAddress(_settings.From!, _settings.FromName), new MailAddress(message.To))
            {
                Subject = message.Subject,
                Body = message.Html,
                IsBodyHtml = true
            };
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            await client.SendMailAsync(mail, timeout.Token);
        }

        private Task WriteToFileAsync(EmailMessage message)
        {
            Directory.CreateDirectory(SimulationFolder);
            string file = Path.Combine(SimulationFolder, $"{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.html");
            return File.WriteAllTextAsync(file, $"""
                <!DOCTYPE html>
                <html lang="tr">
                <head><meta charset="utf-8"><title>{WebUtility.HtmlEncode(message.Subject)}</title></head>
                <body>
                <p style="background:#fff3cd;padding:8px">Simülasyon: bu e-posta gönderilmedi.<br>Kime: {WebUtility.HtmlEncode(message.To)}<br>Konu: {WebUtility.HtmlEncode(message.Subject)}</p>
                {message.Html}
                </body>
                </html>
                """);
        }
    }
}
