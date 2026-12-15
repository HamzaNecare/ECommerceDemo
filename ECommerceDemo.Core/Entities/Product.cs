using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Core.Entities
{
    public class Product : IEntity, IValidatableObject
    {
        public int Id { get; set; }
        [Display(Name = "Adı")]
        public string Name { get; set; }
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }
        [Display(Name = "Resim")]

        public string? Image { get; set; }
        [Display(Name = "Fiyat")]
        public decimal Price { get; set; }
        // İndirimden önceki fiyat; boşsa ürün indirimde değildir. Satış her zaman Price üzerinden yapılır.
        [Display(Name = "Eski Fiyat")]
        public decimal? OldPrice { get; set; }
        [Display(Name = "Ürün Kodu")]
        public string? ProductCode { get; set; }
        [Display(Name = "Stok")]
        public int Stock { get; set; }
        [Display(Name = "Aktif ?")]
        public bool IsActive { get; set; }
        [Display(Name = "Anasayfa")]

        public bool IsHome { get; set; }
        [Display(Name = "Kategori")]

        public int? CategoryId { get; set; }
        [Display(Name = "Kategori")]

        public Category? Category { get; set; }
        [Display(Name = "Marka")]

        public int? BrandId { get; set; }
        [Display(Name = "Marka")]

        public Brand? Brand { get; set; }
        [Display(Name = "Sıra No")]

        public int OrderNo { get; set; }
        [Display(Name = "Kayıt Tarihi"), ScaffoldColumn(false)]

        public DateTime CreateDate { get; set; } = DateTime.Now;

        // İndirim yüzdesi aşağı yuvarlanır, olduğundan büyük gösterilmez.
        public int DiscountPercent => Price >= 0 && OldPrice > Price ? (int)((OldPrice.Value - Price) / OldPrice.Value * 100) : 0;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Price < 0)
            {
                yield return new ValidationResult("Fiyat eksi olamaz!", [nameof(Price)]);
            }
            if (OldPrice <= Price)
            {
                yield return new ValidationResult("Eski fiyat, satış fiyatından büyük olmalı!", [nameof(OldPrice)]);
            }
        }
    }
}
