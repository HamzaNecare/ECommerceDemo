using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Core.Entities
{
    // Sepette kullanılan indirim kodu. Her üye bir kuponu bir kez kullanabilir.
    public class Coupon : IEntity, IValidatableObject
    {
        public int Id { get; set; }
        // Her zaman büyük harfle ve Türkçe harf olmadan kaydedilir.
        [Display(Name = "Kupon Kodu"), Required(ErrorMessage = "{0} boş geçilemez!"), StringLength(30, MinimumLength = 3, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalı!"), RegularExpression("[A-Za-z0-9ıİ-]+", ErrorMessage = "{0} yalnızca İngilizce harf, rakam ve tire içerebilir!")]
        public string Code { get; set; }
        [Display(Name = "İndirim Türü"), EnumDataType(typeof(CouponType), ErrorMessage = "İndirim türünü seçin!")]
        public CouponType Type { get; set; } = CouponType.Percent;
        [Display(Name = "İndirim")]
        public decimal Value { get; set; }
        [Display(Name = "En Az Sepet Tutarı")]
        public decimal? MinTotal { get; set; }
        // Bu gün dahil geçerlidir.
        [Display(Name = "Son Gün"), DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }
        [Display(Name = "Kullanım Sınırı"), Range(1, int.MaxValue, ErrorMessage = "{0} en az {1} olmalı!")]
        public int? UsageLimit { get; set; }
        [Display(Name = "Kullanılan")]
        public int UsedCount { get; set; }
        [Display(Name = "Aktif ?")]
        public bool IsActive { get; set; } = true;
        [Display(Name = "Kayıt Tarihi")]
        public DateTime CreateDate { get; set; } = DateTime.Now;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Value <= 0)
            {
                yield return new ValidationResult("İndirim sıfırdan büyük olmalı!", [nameof(Value)]);
            }
            if (Type == CouponType.Percent && Value > 100)
            {
                yield return new ValidationResult("Yüzde indirimi 100'den büyük olamaz!", [nameof(Value)]);
            }
            if (MinTotal < 0)
            {
                yield return new ValidationResult("Sepet tutarı eksi olamaz!", [nameof(MinTotal)]);
            }
        }
    }
}
