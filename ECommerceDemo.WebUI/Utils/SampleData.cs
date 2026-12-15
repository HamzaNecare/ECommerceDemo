using ECommerceDemo.Core.Entities;
using ECommerceDemo.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Utils
{
    // Yeni kurulan, boş bir veritabanını örnek mağaza verisiyle doldurur: kategoriler, markalar, ürünler,
    // slider, kampanyalar, kuponlar, yorumlar ve siparişleri olan bir demo müşteri.
    // Markalar ve ürünler hayalidir; görseller bu proje için çizilmiş SVG'lerdir (wwwroot/Img altındaki "ornek" klasörleri).
    public static class SampleData
    {
        public const string DemoCustomerEmail = "musteri@example.com";
        public const string DemoCustomerPassword = "Demo1234";

        // Ürün, marka ve sipariş yoksa örnek veriyi ekler ve true döner. Kullanılmış bir mağazaya dokunmaz.
        public static async Task<bool> SeedAsync(DatabaseContext context)
        {
            if (await context.Products.AnyAsync() || await context.Brands.AnyAsync() || await context.Orders.AnyAsync())
            {
                return false;
            }

            var now = DateTime.Now;
            await using var transaction = await context.Database.BeginTransactionAsync();

            // Kategoriler: "Bilgisayar" ve "Elektronik" ilk migration'da gelir, yoksa burada eklenir.
            var computer = await MainCategoryAsync(context, "Bilgisayar", 1);
            var electronics = await MainCategoryAsync(context, "Elektronik", 2);
            var laptops = SubCategory(computer, "Dizüstü Bilgisayar", 1);
            var monitors = SubCategory(computer, "Monitör", 2);
            var peripherals = SubCategory(computer, "Klavye ve Mouse", 3);
            var storage = SubCategory(computer, "Depolama", 4);
            var audio = SubCategory(electronics, "Kulaklık ve Hoparlör", 1);
            var watches = SubCategory(electronics, "Akıllı Saat", 2);
            var power = SubCategory(electronics, "Powerbank", 3);
            context.Categories.AddRange(laptops, monitors, peripherals, storage, audio, watches, power);

            var lumora = NewBrand("Lumora", "Gündelik kullanım için hafif dizüstü bilgisayarlar ve ekranlar.", "marka-lumora.svg", 1);
            var zentrix = NewBrand("Zentrix", "Oyunculara yönelik bilgisayar, monitör ve çevre birimleri.", "marka-zentrix.svg", 2);
            var nordika = NewBrand("Nordika", "Sade tasarımlı klavye ve mouse modelleri.", "marka-nordika.svg", 3);
            var arvelo = NewBrand("Arvelo", "Kablosuz kulaklık ve taşınabilir hoparlörler.", "marka-arvelo.svg", 4);
            var orbita = NewBrand("Orbita", "Akıllı saat ve giyilebilir teknoloji.", "marka-orbita.svg", 5);
            var kayra = NewBrand("Kayra", "Taşınabilir depolama ve şarj ürünleri.", "marka-kayra.svg", 6);
            context.Brands.AddRange(lumora, zentrix, nordika, arvelo, orbita, kayra);

            var airBook = NewProduct("Lumora AirBook 14", "LMR-AB14", laptops, lumora, 32999, 36999, 25, true, "lumora-airbook-14.svg",
                "14 inç 2.8K ekranlı, 1,2 kg ağırlığında ince ve hafif dizüstü bilgisayar. 16 GB RAM ve 512 GB SSD ile ders, ofis ve günlük işlerde hızlıdır; fansız tasarımı sayesinde tamamen sessiz çalışır. Tek şarjla 15 saate kadar kullanım sunar.");
            var raptor = NewProduct("Zentrix Raptor 16", "ZTX-RP16", laptops, zentrix, 54999, null, 8, true, "zentrix-raptor-16.svg",
                "16 inç 240 Hz ekranlı oyuncu dizüstü bilgisayarı. Güçlü ekran kartı, 32 GB RAM ve 1 TB SSD ile yeni oyunları yüksek ayarlarda akıcı oynatır. Çift fanlı soğutma ve RGB aydınlatmalı klavyesiyle uzun oyun seanslarına hazırdır.");
            var view27 = NewProduct("Lumora View 27", "LMR-V27", monitors, lumora, 8499, 9999, 30, true, "lumora-view-27.svg",
                "27 inç QHD (2560x1440) IPS panelli monitör. Geniş renk alanı ve ince çerçeveleriyle hem ofis işleri hem fotoğraf düzenleme için uygundur. Yüksekliği ayarlanabilen ayağı ve titreşimsiz ekranıyla uzun çalışmalarda göz yormaz.");
            var arena = NewProduct("Zentrix Arena 32", "ZTX-AR32", monitors, zentrix, 13999, null, 12, true, "zentrix-arena-32.svg",
                "32 inç 1500R kavisli oyuncu monitörü. 165 Hz yenileme hızı ve 1 ms tepki süresiyle hızlı sahnelerde bile net görüntü verir. Kavisli yapısı geniş bir görüş alanı sunar.");
            var k2 = NewProduct("Nordika K2 Mekanik Klavye", "NRD-K2", peripherals, nordika, 2299, null, 40, true, "nordika-k2.svg",
                "Kompakt %75 düzenli kablosuz mekanik klavye. Bluetooth ve 2.4 GHz bağlantıyla üç cihaz arasında tek tuşla geçiş yapılır. Türkçe Q tuş dizilimi, değiştirilebilir tuş anahtarları ve beyaz arka aydınlatma içerir.");
            var glide = NewProduct("Nordika Glide Kablosuz Mouse", "NRD-GL", peripherals, nordika, 649, null, 120, false, "nordika-glide.svg",
                "Sessiz tıklamalı, ergonomik kablosuz mouse. Tek AA pille 18 aya kadar çalışır, 4000 DPI sensörü her yüzeyde hassas hareket sağlar. USB alıcısı mouse'un içinde saklanır.");
            var venom = NewProduct("Zentrix Venom Oyuncu Mouse", "ZTX-VN", peripherals, zentrix, 1199, 1499, 60, true, "zentrix-venom.svg",
                "65 gram hafif gövdeli oyuncu mouse'u. 26.000 DPI sensör, ayarlanabilir RGB aydınlatma ve 6 programlanabilir tuş sunar. Örgülü esnek kablosu masada takılmadan kayar.");
            var studio = NewProduct("Arvelo Studio Kablosuz Kulaklık", "ARV-ST", audio, arvelo, 3499, 4299, 35, true, "arvelo-studio.svg",
                "Aktif gürültü engellemeli kulak üstü Bluetooth kulaklık. 40 saate kadar pil ömrü, hızlı şarj ve yumuşak yastıklarıyla uzun süre rahat dinleme sunar. Katlanabilir yapısı ve taşıma kılıfıyla yolculuk için idealdir.");
            var pulse = NewProduct("Arvelo Pulse Bluetooth Hoparlör", "ARV-PL", audio, arvelo, 1899, null, 45, false, "arvelo-pulse.svg",
                "Suya ve toza dayanıklı (IP67) taşınabilir Bluetooth hoparlör. 360 derece ses ve güçlü bas ile 20 saate kadar çalar. İki hoparlörü eşleştirerek stereo ses elde edebilirsiniz.");
            var fit3 = NewProduct("Orbita Fit 3 Akıllı Saat", "ORB-F3", watches, orbita, 2799, null, 50, true, "orbita-fit-3.svg",
                "Nabız, uyku ve adım takibi yapan akıllı saat. AMOLED ekran, 100'den fazla spor modu ve 10 güne kadar pil ömrü sunar. Telefonunuza gelen bildirimleri bileğinizden görebilirsiniz.");
            var ssd = NewProduct("Kayra 1 TB Taşınabilir SSD", "KYR-SSD1", storage, kayra, 2599, null, 4, false, "kayra-ssd-1tb.svg",
                "Avuç içi boyutunda 1 TB taşınabilir SSD. USB-C bağlantısıyla 1050 MB/sn'ye varan okuma hızı sunar, büyük dosyaları saniyeler içinde aktarır. Darbeye dayanıklı kasası çantada güvenle taşınır.");
            var powerBank = NewProduct("Kayra PowerBank 20.000 mAh", "KYR-PB20", power, kayra, 899, null, 0, false, "kayra-powerbank-20000.svg",
                "20.000 mAh kapasiteli, 22,5 W hızlı şarj destekli taşınabilir şarj cihazı. USB-C ve USB-A çıkışlarıyla iki cihazı aynı anda şarj eder ve bir telefonu yaklaşık 4 kez doldurur.");
            var products = new[] { airBook, raptor, view27, arena, k2, glide, venom, studio, pulse, fit3, ssd, powerBank };
            for (int i = 0; i < products.Length; i++)
            {
                products[i].OrderNo = i + 1;
                products[i].CreateDate = now.AddDays(i - 30);
            }
            context.Products.AddRange(products);

            // Renk seçenekleri ürün sayfasında ek fotoğraf olarak görünür.
            context.ProductImages.AddRange(
                new ProductImage { Product = airBook, Image = "ornek/lumora-airbook-14-gri.svg" },
                new ProductImage { Product = k2, Image = "ornek/nordika-k2-beyaz.svg" },
                new ProductImage { Product = studio, Image = "ornek/arvelo-studio-beyaz.svg" },
                new ProductImage { Product = fit3, Image = "ornek/orbita-fit-3-turuncu.svg" });

            context.News.AddRange(
                new News
                {
                    Name = "İlk siparişine %10 indirim",
                    Description = "Mağazamıza hoş geldin! Sepet sayfasında HOSGELDIN10 kodunu yazarak siparişinde %10 indirim kazanabilirsin. Her üye kuponu bir kez kullanabilir.",
                    Image = "ornek/kampanya-hosgeldin.svg",
                    CreateDate = now.AddDays(-20)
                },
                new News
                {
                    Name = "1.500 TL üzerine 150 TL indirim",
                    Description = "Sepet tutarın 1.500 TL ve üzerindeyse INDIRIM150 koduyla 150 TL indirim senin. Kupon her üye için bir kez geçerlidir.",
                    Image = "ornek/kampanya-150tl.svg",
                    CreateDate = now.AddDays(-10)
                });

            context.Coupons.AddRange(
                new Coupon { Code = "HOSGELDIN10", Type = CouponType.Percent, Value = 10, CreateDate = now.AddDays(-20) },
                new Coupon { Code = "INDIRIM150", Type = CouponType.Amount, Value = 150, MinTotal = 1500, CreateDate = now.AddDays(-10) });

            // Demo müşteri ile giriş yapılabilir; yorum yazan diğer üyelerin şifresi rastgeledir.
            var demo = NewUser("Deniz", "Demir", DemoCustomerEmail, DemoCustomerPassword, "05551234567", now.AddDays(-25));
            var ayse = NewUser("Ayşe", "Kaya", "ayse.kaya@example.com", Guid.NewGuid().ToString(), null, now.AddDays(-28));
            var mert = NewUser("Mert", "Yıldız", "mert.yildiz@example.com", Guid.NewGuid().ToString(), null, now.AddDays(-27));
            context.AppUsers.AddRange(demo, ayse, mert);

            context.ProductReviews.AddRange(
                NewReview(studio, demo, 5, "Gürültü engelleme beklediğimden iyi, metroda müzik dinlerken dışarıdaki sesi neredeyse hiç duymuyorum.", now.AddDays(-4)),
                NewReview(studio, ayse, 4, "Ses kalitesi çok iyi. Uzun süre takınca biraz ısınıyor ama yine de memnunum.", now.AddDays(-15)),
                NewReview(airBook, mert, 5, "Çok hafif, çantada yer kaplamıyor. Pil gerçekten bütün gün gidiyor.", now.AddDays(-12)),
                NewReview(airBook, ayse, 5, "Ders ve ofis işleri için birebir. Ekranı çok net.", now.AddDays(-8)),
                NewReview(k2, mert, 4, "Tuş hissi güzel, Türkçe dizilim olması büyük artı. Sadece biraz sesli.", now.AddDays(-9)),
                NewReview(venom, ayse, 5, "Elde çok hafif, oyunlarda hiç takılmadı.", now.AddDays(-6)),
                NewReview(fit3, mert, 3, "Uyku takibi iyi ama adım sayısını bazen fazla sayıyor.", now.AddDays(-3)),
                // Onay bekleyen yorum: panelde "Yorumlar" ekranında görünür.
                NewReview(pulse, ayse, 5, "Kamp için aldım, sesi çok güçlü. Yağmurda da sorunsuz çalıştı.", now.AddHours(-5), approved: false));

            context.Favorites.AddRange(
                new Favorite { AppUser = demo, Product = raptor },
                new Favorite { AppUser = demo, Product = fit3 });

            context.Orders.AddRange(
                NewOrder(demo, OrderStatus.Delivered, now.AddDays(-9), now.AddDays(-6), "DK100245871", null, (studio, 1), (glide, 1)),
                NewOrder(demo, OrderStatus.Shipped, now.AddDays(-2), now.AddDays(-1), "DK100251390", "Mesai saatlerinde teslim edilirse sevinirim.", (view27, 1)),
                NewOrder(demo, OrderStatus.Preparing, now.AddHours(-3), null, null, null, (fit3, 1), (venom, 1)));

            await context.SaveChangesAsync();

            // Slider bağlantıları kayıt numaralarına göre oluşturulur.
            context.Sliders.AddRange(
                new Slider { Title = "Yeni nesil dizüstü bilgisayarlar", Description = "Hafif, sessiz ve gün boyu pil: Lumora AirBook 14 şimdi indirimde.", Image = "ornek/slider-dizustu.svg", Link = $"/Products/Details/{airBook.Id}" },
                new Slider { Title = "Oyuncu ekipmanlarında fırsat", Description = "Zentrix bilgisayar, monitör ve mouse modellerini keşfet.", Image = "ornek/slider-oyuncu.svg", Link = $"/Brands/Details/{zentrix.Id}" },
                new Slider { Title = "Müziği her yere taşı", Description = "Arvelo kulaklık ve hoparlörlerle kesintisiz ses.", Image = "ornek/slider-ses.svg", Link = $"/Categories/Index/{audio.Id}" });
            await context.SaveChangesAsync();

            await transaction.CommitAsync();
            return true;
        }

        private static async Task<Category> MainCategoryAsync(DatabaseContext context, string name, int orderNo)
        {
            var category = await context.Categories.FirstOrDefaultAsync(c => c.ParentId == 0 && c.Name == name);
            if (category == null)
            {
                category = new Category { Name = name, IsActive = true, IsTopMenu = true, OrderNo = orderNo };
                context.Categories.Add(category);
                await context.SaveChangesAsync();
            }
            return category;
        }

        private static Category SubCategory(Category parent, string name, int orderNo) =>
            new() { Name = name, ParentId = parent.Id, IsActive = true, IsTopMenu = true, OrderNo = orderNo };

        private static Brand NewBrand(string name, string description, string logo, int orderNo) =>
            new() { Name = name, Description = description, Logo = "ornek/" + logo, IsActive = true, OrderNo = orderNo };

        private static Product NewProduct(string name, string code, Category category, Brand brand, decimal price, decimal? oldPrice,
            int stock, bool isHome, string image, string description) =>
            new()
            {
                Name = name,
                ProductCode = code,
                Category = category,
                Brand = brand,
                Price = price,
                OldPrice = oldPrice,
                Stock = stock,
                IsActive = true,
                IsHome = isHome,
                Image = "ornek/" + image,
                Description = description
            };

        private static AppUser NewUser(string name, string surname, string email, string password, string? phone, DateTime createDate) =>
            new()
            {
                Name = name,
                Surname = surname,
                Email = email,
                Password = PasswordHelper.Hash(password),
                Phone = phone,
                IsActive = true,
                CreateDate = createDate
            };

        private static ProductReview NewReview(Product product, AppUser user, int rating, string comment, DateTime createDate, bool approved = true) =>
            new() { Product = product, AppUser = user, Rating = rating, Comment = comment, IsApproved = approved, CreateDate = createDate };

        private static Order NewOrder(AppUser user, OrderStatus status, DateTime createDate, DateTime? statusDate, string? trackingNumber,
            string? note, params (Product Product, int Quantity)[] lines)
        {
            var order = new Order
            {
                AppUser = user,
                CheckoutKey = Guid.NewGuid(),
                Status = status,
                PaymentType = PaymentSimulator.PaymentType,
                FullName = user.Name + " " + user.Surname,
                Phone = user.Phone ?? "",
                City = "İstanbul",
                District = "Kadıköy",
                Address = "Örnek Mahallesi, Demo Sokak No: 12 Daire: 3",
                Note = note,
                CreateDate = createDate,
                StatusDate = statusDate,
                CargoCompany = trackingNumber == null ? null : "Demo Kargo",
                TrackingNumber = trackingNumber
            };
            foreach (var (product, quantity) in lines)
            {
                order.Lines.Add(new OrderLine { Product = product, ProductName = product.Name, UnitPrice = product.Price, Quantity = quantity });
            }
            order.TotalPrice = order.Lines.Sum(l => l.Total);
            return order;
        }
    }
}
