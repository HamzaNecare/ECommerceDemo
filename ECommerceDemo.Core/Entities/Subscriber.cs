using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Core.Entities
{
    // Alt menüdeki "Abone Ol" kutusundan kampanya duyurusu almak isteyenler
    public class Subscriber : IEntity
    {
        public int Id { get; set; }
        [Display(Name = "Email"), Required(ErrorMessage = "{0} boş geçilemez!"), EmailAddress(ErrorMessage = "Geçerli bir email adresi girin!"), StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string Email { get; set; }
        [Display(Name = "Kayıt Tarihi"), ScaffoldColumn(false)]
        public DateTime CreateDate { get; set; } = DateTime.Now;
    }
}
