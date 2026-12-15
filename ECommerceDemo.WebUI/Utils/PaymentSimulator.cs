using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Utils
{
    public enum TestCard
    {
        [Display(Name = "Onaylanan test kartı")]
        Approved = 1,
        [Display(Name = "Reddedilen test kartı")]
        Declined = 2
    }

    // SİMÜLASYON: para çekilmez, kart bilgisi alınmaz. Gerçek ödemeye (iyzico vb.) geçerken bu sınıfın yerini o alacak.
    public class PaymentSimulator
    {
        public const string PaymentType = "Test Ödemesi";

        public static bool Pay(TestCard card)
        {
            return card == TestCard.Approved;
        }
    }
}
