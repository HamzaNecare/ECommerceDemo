using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Models
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "{0} boş geçilemez!"), EmailAddress(ErrorMessage = "Geçerli bir email adresi girin!"), StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string Email { get; set; }
    }
}
