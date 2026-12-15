using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Models
{
    public class RegisterViewModel
    {
        [Display(Name = "Adı"), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string Name { get; set; }

        [Display(Name = "Soyadı"), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "{0} boş geçilemez!"), EmailAddress(ErrorMessage = "Geçerli bir email adresi girin!"), StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string Email { get; set; }

        [Display(Name = "Telefon"), StringLength(15, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string? Phone { get; set; }

        [Display(Name = "Şifre"), DataType(DataType.Password), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(100, MinimumLength = 8, ErrorMessage = "{0} en az {2} karakter olmalı!")]
        public string Password { get; set; }

        [Display(Name = "Şifre (Tekrar)"), DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Şifreler aynı değil!")]
        public string? PasswordConfirm { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
