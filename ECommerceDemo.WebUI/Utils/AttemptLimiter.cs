using Microsoft.Extensions.Caching.Memory;

namespace ECommerceDemo.Utils
{
    // Kısa sürede çok fazla giriş veya şifre sıfırlama denemesini engeller. Sayaçlar bellektedir, uygulama yeniden başlayınca sıfırlanır.
    // Site bir ara sunucunun (nginx, Cloudflare vb.) arkasında yayınlanırsa ziyaretçi IP'si için UseForwardedHeaders ayarlanmalıdır.
    public sealed class AttemptLimiter : IDisposable
    {
        public const string Message = "Çok fazla deneme yapıldı. Lütfen 15 dakika sonra tekrar deneyin.";

        private static readonly TimeSpan Window = TimeSpan.FromMinutes(15);
        private const int LoginsPerAccount = 5;
        private const int LoginsPerIp = 30;
        private const int ResetsPerAccount = 3;
        private const int ResetsPerIp = 10;

        private sealed class Counter
        {
            public int Value;
        }

        private readonly MemoryCache _counters = new(new MemoryCacheOptions());
        private readonly object _lock = new();

        // Şifre kontrolünden önce çağrılır; deneme baştan sayılır ki aynı anda gönderilen istekler sınırı aşamasın.
        // Hesap sayacı IP ile birlikte tutulur: başkası yanlış şifre deneyerek hesabın sahibini dışarıda bırakamaz.
        public bool TryLogin(HttpContext httpContext, string email)
        {
            return TryAcquire(LoginIpKey(httpContext), LoginsPerIp) && TryAcquire(LoginKey(httpContext, email), LoginsPerAccount);
        }

        // Başarılı giriş hatalı deneme sayılmaz.
        public void LoginSucceeded(HttpContext httpContext, string email)
        {
            lock (_lock)
            {
                _counters.Remove(LoginKey(httpContext, email));
                if (_counters.TryGetValue(LoginIpKey(httpContext), out Counter? counter) && counter!.Value > 0)
                {
                    counter.Value--;
                }
            }
        }

        public bool TryRequestReset(HttpContext httpContext)
        {
            return TryAcquire("sifirlama-ip:" + GetIp(httpContext), ResetsPerIp);
        }

        // Aynı adrese üst üste sıfırlama e-postası gönderilmesini engeller.
        public bool TrySendReset(string email)
        {
            return TryAcquire("sifirlama:" + email, ResetsPerAccount);
        }

        public void Dispose()
        {
            _counters.Dispose();
        }

        private bool TryAcquire(string key, int limit)
        {
            lock (_lock)
            {
                var counter = _counters.GetOrCreate(key, entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = Window;
                    return new Counter();
                })!;
                if (counter.Value >= limit)
                {
                    return false;
                }
                counter.Value++;
                return true;
            }
        }

        private static string LoginIpKey(HttpContext httpContext) => "giris-ip:" + GetIp(httpContext);

        private static string LoginKey(HttpContext httpContext, string email) => $"giris:{GetIp(httpContext)}:{email}";

        private static string GetIp(HttpContext httpContext) => httpContext.Connection.RemoteIpAddress?.ToString() ?? "";
    }
}
