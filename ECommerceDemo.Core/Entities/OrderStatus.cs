using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Core.Entities
{
    public enum OrderStatus
    {
        [Display(Name = "Hazırlanıyor")]
        Preparing = 1,
        [Display(Name = "Kargoya Verildi")]
        Shipped = 2,
        [Display(Name = "Teslim Edildi")]
        Delivered = 3,
        [Display(Name = "İptal Edildi")]
        Cancelled = 4,
        [Display(Name = "İade İstendi")]
        ReturnRequested = 5,
        [Display(Name = "İade Edildi")]
        Returned = 6
    }
}
