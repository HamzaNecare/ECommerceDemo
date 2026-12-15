using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Models
{
    public class CheckoutViewModel
    {
        [Display(Name = "Ad Soyad"), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string FullName { get; set; }

        [Display(Name = "Telefon"), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(15, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string Phone { get; set; }

        [Display(Name = "İl"), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string City { get; set; }

        [Display(Name = "İlçe"), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string District { get; set; }

        [Display(Name = "Adres"), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(250, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string Address { get; set; }

        [Display(Name = "Sipariş Notu"), StringLength(250, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string? Note { get; set; }

        [Display(Name = "Test Kartı"), Required(ErrorMessage = "Bir test kartı seçin!"), EnumDataType(typeof(TestCard), ErrorMessage = "Bir test kartı seçin!")]
        public TestCard? Card { get; set; }

        public Guid CheckoutKey { get; set; }

        // Müşterinin ekranda gördüğü toplam; bu sırada fiyat değiştiyse sipariş onaysız tamamlanmaz.
        public decimal ExpectedTotal { get; set; }

        [BindNever, ValidateNever]
        public CartViewModel Cart { get; set; } = new();
    }
}
