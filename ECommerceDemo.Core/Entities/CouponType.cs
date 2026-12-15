using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Core.Entities
{
    public enum CouponType
    {
        [Display(Name = "Yüzde (%)")]
        Percent = 1,
        [Display(Name = "Tutar (₺)")]
        Amount = 2
    }
}
