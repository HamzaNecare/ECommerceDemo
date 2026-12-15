using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Models
{
    public class ProfileViewModel
    {
        [Display(Name = "Adı"), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string Name { get; set; }

        [Display(Name = "Soyadı"), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string Surname { get; set; }

        [Display(Name = "Telefon"), StringLength(15, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string? Phone { get; set; }

        // Yalnızca gösterilir, formdan değiştirilemez.
        public string? Email { get; set; }
    }
}
