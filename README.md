# ECommerceDemo

ASP.NET Core MVC ile yazılmış örnek bir e-ticaret sitesi. Müşteri tarafında ürün arama, sepet, kupon, test ödemesi ve sipariş takibi; yönetim panelinde ürün, sipariş, kupon ve yorum yönetimi bulunur.

> Bu bir demo projedir: gerçek ödeme alınmaz, e-postalar gönderilmez, ürünler ve markalar hayalidir.

![Anasayfa](docs/ekran/anasayfa.png)

## Ekran görüntüleri

| Ürün sayfası | Kategori ve filtreler |
| --- | --- |
| ![Ürün sayfası](docs/ekran/urun.png) | ![Kategori listesi](docs/ekran/liste.png) |
| **Sepet ve kupon** | **Sipariş takibi** |
| ![Sepet](docs/ekran/sepet.png) | ![Sipariş takibi](docs/ekran/siparis.png) |
| **Yönetim paneli** | **Panelde sipariş** |
| ![Yönetim paneli](docs/ekran/panel.png) | ![Panelde sipariş](docs/ekran/panel-siparis.png) |

<img src="docs/ekran/telefon.png" alt="Telefon görünümü" width="300">

## Özellikler

**Mağaza**
- Kategori ve marka sayfaları; arama, fiyat aralığı, sıralama ve sayfalama
- Ürün sayfasında çoklu fotoğraf, eski fiyat ve indirim oranı, puanlı yorumlar
- Üyelik, şifre değiştirme, e-postayla şifre sıfırlama
- Sepet, kupon kodu (yüzde ya da tutar indirimi, en az sepet tutarı, son gün, kullanım sınırı)
- Test kartıyla ödeme: onaylanan ve reddedilen kart senaryoları
- Siparişlerim: durum takibi, kargo takip numarası, iptal ve iade isteği
- Favoriler, bülten aboneliği, iletişim formu

**Yönetim paneli**
- Ana ekran: bekleyen siparişler, aylık ciro, son 30 günün ciro grafiği, azalan stoklar
- Ürün, kategori, marka, slider ve kampanya yönetimi
- Sipariş durumu, kargo bilgisi, iade onayı; durum değişince müşteriye e-posta
- Kupon yönetimi, yorum onayı, üye, iletişim formu ve abone listeleri

**Güvenlik ve tutarlılık**
- Şifreler ASP.NET Core `PasswordHasher` ile hash'lenir; giriş denemeleri 15 dakikalık pencerede sınırlanır
- Tüm formlarda antiforgery koruması
- Yüklenen dosyalar içeriğine bakılarak doğrulanır (jpg, png, gif, webp, en fazla 5 MB), adları rastgele üretilir
- Stok ve kupon kullanımı aynı anda gelen siparişlerde de tutarlı kalır; aynı sipariş formu iki kez gönderilse de tek sipariş oluşur

## Teknolojiler

- .NET 9, ASP.NET Core MVC (Admin için ayrı Area)
- Entity Framework Core 9, SQL Server
- Bootstrap 5, Bootstrap Icons, jQuery Validation
- Çerez tabanlı kimlik doğrulama, rol bazlı yetkilendirme
- Yönetim paneli teması: [SB Admin](https://startbootstrap.com/template/sb-admin) (MIT)

## Proje yapısı

| Proje | İçerik |
| --- | --- |
| `ECommerceDemo.Core` | Varlık sınıfları (ürün, sipariş, kupon, üye...) |
| `ECommerceDemo.Data` | `DatabaseContext`, tablo ayarları ve migration'lar |
| `ECommerceDemo.WebUI` | MVC uygulaması: mağaza, `Areas/Admin` altında yönetim paneli, `Utils` altında sepet, kupon, sipariş ve e-posta yardımcıları |

## Kurulum

Gerekenler: [.NET 9 SDK](https://dotnet.microsoft.com/download) ve SQL Server LocalDB (Visual Studio ile birlikte gelir) ya da SQL Server Express.

```bash
git clone https://github.com/HamzaNecare/ECommerceDemo.git
cd ECommerceDemo
dotnet run --project ECommerceDemo.WebUI
```

Site `http://localhost:5027` adresinde açılır. Geliştirme ortamında veritabanı yoksa oluşturulur ve örnek ürünler, kampanyalar ve demo müşteri otomatik eklenir. Visual Studio'da `ECommerceDemo.sln` açılıp çalıştırılabilir.

Varsayılan bağlantı LocalDB'yi kullanır. SQL Server Express kullanmak için bağlantıyı kendi bilgisayarınıza özel ayarlara yazın:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=ECommerceDemo;Trusted_Connection=True;TrustServerCertificate=True" --project ECommerceDemo.WebUI
```

## Demo hesaplar

| Rol | E-posta | Şifre | Giriş sayfası |
| --- | --- | --- | --- |
| Müşteri | `musteri@example.com` | `Demo1234` | `/Account/Login` |
| Yönetici | `admin@admin.com` | `Admin1234` | `/Admin/Login` |

Kupon kodları: `HOSGELDIN10` (%10 indirim), `INDIRIM150` (1.500 TL üzeri siparişte 150 TL indirim).

## Simülasyonlar

- **Ödeme:** Kart bilgisi alınmaz. Ödeme adımında "onaylanan" ya da "reddedilen" test kartı seçilir; siparişler "Test Ödemesi" olarak kaydedilir.
- **E-posta:** `appsettings.json` içindeki `Email:Host` boşken e-postalar gönderilmez, `ECommerceDemo.WebUI/App_Data/Epostalar` klasörüne HTML dosyası olarak kaydedilir. Sipariş onayı, durum değişikliği ve şifre sıfırlama bağlantısı buradan açılabilir.

## Görseller

Ürün, marka, slider ve kampanya görselleri bu proje için çizilmiş SVG dosyalarıdır (`wwwroot/Img` altındaki `ornek` klasörleri). Panelden yüklenen görseller depoya eklenmez.

## Lisans

[MIT](LICENSE)
