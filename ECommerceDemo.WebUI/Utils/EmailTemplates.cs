using ECommerceDemo.Core.Entities;
using System.Net;
using System.Text;

namespace ECommerceDemo.Utils
{
    public static class EmailTemplates
    {
        public static EmailMessage PasswordReset(AppUser user, string link)
        {
            return new EmailMessage(user.Email, "Şifre sıfırlama", Layout($"""
                <p>Merhaba {Encode(user.Name)},</p>
                <p>Hesabınız için şifre sıfırlama istendi. Yeni şifrenizi belirlemek için aşağıdaki bağlantıya tıklayın. Bağlantı 1 saat geçerlidir ve bir kez kullanılabilir.</p>
                <p><a href="{Encode(link)}">Yeni şifre belirle</a></p>
                <p>Bu isteği siz yapmadıysanız bir şey yapmanıza gerek yok, şifreniz değişmez.</p>
                """));
        }

        public static EmailMessage OrderReceived(Order order, string to, string link)
        {
            var lines = new StringBuilder();
            foreach (var line in order.Lines)
            {
                lines.Append($"""<tr><td style="padding:4px 16px 4px 0">{Encode(line.ProductName)} x {line.Quantity}</td><td align="right">{Encode(line.Total.ToString("c"))}</td></tr>""");
            }
            if (order.Discount > 0)
            {
                lines.Append($"""<tr><td style="padding:4px 16px 4px 0">İndirim ({Encode(order.CouponCode)})</td><td align="right">-{Encode(order.Discount.ToString("c"))}</td></tr>""");
            }
            string paymentNote = order.PaymentType == PaymentSimulator.PaymentType ? "<p>Ödeme test amaçlıdır, para çekilmedi.</p>" : "";

            return new EmailMessage(to, $"Siparişiniz alındı (No: {order.Id})", Layout($"""
                <p>Merhaba {Encode(order.FullName)},</p>
                <p>{order.Id} numaralı siparişinizi aldık, teşekkür ederiz.</p>
                <table>{lines}<tr><td style="padding:4px 16px 4px 0"><strong>Toplam</strong></td><td align="right"><strong>{Encode(order.TotalPrice.ToString("c"))}</strong></td></tr></table>
                {paymentNote}
                <p><strong>Teslimat adresi:</strong><br>{Encode(order.Address)}<br>{Encode(order.District)} / {Encode(order.City)}</p>
                <p><a href="{Encode(link)}">Siparişi görüntüle</a></p>
                """));
        }

        // "Hazırlanıyor" dışındaki durum değişiklikleri için. İade isteğinin reddi ayrı bir e-postadır: ReturnRejected
        public static EmailMessage OrderStatusChanged(Order order, string link)
        {
            string paymentNote = order.PaymentType == PaymentSimulator.PaymentType ? "<p>Ödeme test amaçlıydı, hesabınıza yapılacak bir iade yok.</p>" : "";
            string cargo = order.CargoCompany == null && order.TrackingNumber == null ? "" : $"""
                <p><strong>Kargo:</strong> {Encode(order.CargoCompany ?? "-")}<br><strong>Takip No:</strong> {Encode(order.TrackingNumber ?? "-")}</p>
                """;
            var (subject, content) = order.Status switch
            {
                OrderStatus.Shipped => ("Siparişiniz kargoya verildi", $"<p>{order.Id} numaralı siparişiniz kargoya verildi.</p>{cargo}"),
                OrderStatus.Delivered => ("Siparişiniz teslim edildi", $"<p>{order.Id} numaralı siparişiniz teslim edildi.{(order.ReturnReason == null ? $" {OrderHelper.ReturnDays} gün içinde sipariş sayfasından iade isteyebilirsiniz." : "")}</p>"),
                OrderStatus.Cancelled => ("Siparişiniz iptal edildi", $"<p>{order.Id} numaralı siparişiniz iptal edildi.</p>{paymentNote}"),
                OrderStatus.ReturnRequested => ("İade isteğiniz alındı", $"<p>{order.Id} numaralı siparişiniz için iade isteğinizi aldık. İnceleyip size bilgi vereceğiz.</p>"),
                OrderStatus.Returned => ("İade isteğiniz kabul edildi", $"<p>{order.Id} numaralı siparişiniz için iade isteğiniz kabul edildi.</p>{Answer(order)}{paymentNote}"),
                _ => throw new ArgumentException($"Bu durum için e-posta yok: {order.Status}", nameof(order))
            };
            return OrderMessage(order, subject, content, link);
        }

        public static EmailMessage ReturnRejected(Order order, string link)
        {
            return OrderMessage(order, "İade isteğiniz kabul edilmedi", $"<p>{order.Id} numaralı siparişiniz için iade isteğiniz kabul edilmedi.</p>{Answer(order)}", link);
        }

        private static EmailMessage OrderMessage(Order order, string subject, string content, string link)
        {
            return new EmailMessage(order.AppUser!.Email, $"{subject} (No: {order.Id})", Layout($"""
                <p>Merhaba {Encode(order.FullName)},</p>
                {content}
                <p><a href="{Encode(link)}">Siparişi görüntüle</a></p>
                """));
        }

        private static string Answer(Order order)
        {
            return order.ReturnAnswer == null ? "" : $"""<p style="white-space:pre-line"><strong>Cevabımız:</strong> {Encode(order.ReturnAnswer)}</p>""";
        }

        private static string Layout(string content)
        {
            return $"""<div style="font-family:Arial,sans-serif;font-size:15px;line-height:1.5;max-width:560px">{content}<p>ECommerceDemo</p></div>""";
        }

        // Kullanıcının yazdığı metinler e-postada HTML olarak çalışmamalı.
        private static string Encode(string? text)
        {
            return WebUtility.HtmlEncode(text ?? "");
        }
    }
}
