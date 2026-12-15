using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Models
{
    public class ReviewFormViewModel
    {
        [Display(Name = "Puanınız"), Required(ErrorMessage = "Lütfen puan seçin!"), Range(1, 5, ErrorMessage = "Puan {1} ile {2} arasında olmalı!")]
        public int? Rating { get; set; }

        [Display(Name = "Yorumunuz"), Required(ErrorMessage = "Yorum boş geçilemez!"), StringLength(1000, ErrorMessage = "Yorum en fazla {1} karakter olabilir!")]
        public string Comment { get; set; }
    }
}
