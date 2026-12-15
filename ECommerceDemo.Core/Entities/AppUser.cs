using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Core.Entities
{
    public class AppUser : IEntity
    {
        public int Id { get; set; }
        
        [Display(Name="Adı")]
        public string Name { get; set; }
        
        [Display(Name="Soyadı")]
        public string Surname { get; set; }
        
        [Display(Name="Şifre")]
        public string Password { get; set; }
        public string Email { get; set; }
        [Display(Name="Telefon")]
        public string? Phone { get; set; }
        [Display(Name="Kullanıcı Adı")]
        public string? Username { get; set; }

        [Display(Name="Aktif ?")]
        public bool IsActive { get; set; } 
        [Display(Name="Admin ?")]
        public bool IsAdmin { get; set; }
        [Display(Name="Kayıt Tarihi"), ScaffoldColumn(false)]
        public DateTime CreateDate { get; set; } = DateTime.Now;
        [ScaffoldColumn(false)]
        public Guid? UserGuid { get; set; } = Guid.NewGuid();
    }
}
