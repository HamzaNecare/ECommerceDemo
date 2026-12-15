using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Core.Entities
{
    // Ürünün ek fotoğrafları. Ana resim Product.Image alanındadır.
    public class ProductImage : IEntity
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        [Display(Name = "Resim")]
        public string Image { get; set; }
    }
}
