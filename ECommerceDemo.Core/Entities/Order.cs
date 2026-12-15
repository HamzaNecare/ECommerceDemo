using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Core.Entities
{
    public class Order : IEntity
    {
        [Display(Name = "Sipariş No")]
        public int Id { get; set; }
        public int AppUserId { get; set; }
        [Display(Name = "Müşteri")]
        public AppUser? AppUser { get; set; }
        // Sipariş formu açılırken üretilir; form iki kez gönderilse bile tek sipariş oluşmasını sağlar.
        public Guid CheckoutKey { get; set; }
        [Display(Name = "Durum")]
        public OrderStatus Status { get; set; } = OrderStatus.Preparing;
        [Display(Name = "Ödeme")]
        public string PaymentType { get; set; }
        // Müşterinin ödediği tutar; kupon indirimi düşülmüştür.
        [Display(Name = "Toplam")]
        public decimal TotalPrice { get; set; }
        [Display(Name = "İndirim")]
        public decimal Discount { get; set; }
        // Kupon sonradan silinse de kodu siparişte kalır.
        public int? CouponId { get; set; }
        public Coupon? Coupon { get; set; }
        [Display(Name = "Kupon Kodu")]
        public string? CouponCode { get; set; }
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; }
        [Display(Name = "Telefon")]
        public string Phone { get; set; }
        [Display(Name = "İl")]
        public string City { get; set; }
        [Display(Name = "İlçe")]
        public string District { get; set; }
        [Display(Name = "Adres")]
        public string Address { get; set; }
        [Display(Name = "Sipariş Notu")]
        public string? Note { get; set; }
        [Display(Name = "Sipariş Tarihi")]
        public DateTime CreateDate { get; set; } = DateTime.Now;
        // Durumun son değiştiği an; sipariş yeniyse boştur.
        [Display(Name = "Durum Tarihi")]
        public DateTime? StatusDate { get; set; }
        [Display(Name = "Kargo Firması")]
        public string? CargoCompany { get; set; }
        [Display(Name = "Takip No")]
        public string? TrackingNumber { get; set; }
        // Müşteri iade isteyince dolar. İstek reddedilse de kalır, böylece ikinci kez istenemez.
        [Display(Name = "İade Nedeni")]
        public string? ReturnReason { get; set; }
        [Display(Name = "İade Cevabı")]
        public string? ReturnAnswer { get; set; }
        public IList<OrderLine> Lines { get; set; } = new List<OrderLine>();
    }
}
