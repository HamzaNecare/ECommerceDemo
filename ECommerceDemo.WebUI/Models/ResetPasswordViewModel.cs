using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Models
{
    public class ResetPasswordViewModel
    {
        public string? Token { get; set; }

        [Display(Name = "Yeni Şifre"), DataType(DataType.Password), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(100, MinimumLength = 8, ErrorMessage = "{0} en az {2} karakter olmalı!")]
        public string NewPassword { get; set; }

        [Display(Name = "Yeni Şifre (Tekrar)"), DataType(DataType.Password), Compare(nameof(NewPassword), ErrorMessage = "Şifreler aynı değil!")]
        public string? NewPasswordConfirm { get; set; }
    }
}
