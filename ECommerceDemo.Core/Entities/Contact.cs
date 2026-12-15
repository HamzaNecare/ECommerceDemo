using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceDemo.Core.Entities
{
    public class Contact : IEntity
    {
        public int Id { get; set; }
        [Display(Name = "Adı"), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]

        public string Name { get; set; }
        [Display(Name = "Soyadı"), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]

        public string Surname { get; set; }
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi girin!"), StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string? Email { get; set; }
        [Display(Name = "Telefon"), StringLength(20, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]

        public string? Phone { get; set; }
        [Display(Name="Mesaj"), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(500, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]

        public string Message { get; set; }
        [Display(Name = "Kayıt Tarihi"), ScaffoldColumn(false)]

        public DateTime CreateDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }
}
