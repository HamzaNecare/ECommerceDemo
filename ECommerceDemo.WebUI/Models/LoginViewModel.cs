using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Models
{
    public class LoginViewModel
    {
        [Display(Name = "Email"), Required(ErrorMessage = "Email boş geçilemez!"), StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string Email { get; set; }

        [Display(Name = "Şifre"), DataType(DataType.Password), Required(ErrorMessage = "Şifre boş geçilemez!")]
        public string Password { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
