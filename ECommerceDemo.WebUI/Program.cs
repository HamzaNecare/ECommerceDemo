using ECommerceDemo.Data;
using ECommerceDemo.Models;
using ECommerceDemo.Utils;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Formda boş veya hatalı yazılan sayı ve tarihler için Türkçe mesajlar
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustNotBeNullAccessor(_ => "Bu alan boş geçilemez!");
    messages.SetValueMustBeANumberAccessor(name => $"{name} bir sayı olmalı!");
    messages.SetValueIsInvalidAccessor(value => $"'{value}' değeri geçerli değil!");
    messages.SetAttemptedValueIsInvalidAccessor((value, name) => $"'{value}' değeri {name} için geçerli değil!");
});

builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddSingleton<EmailService>();
builder.Services.AddHostedService(services => services.GetRequiredService<EmailService>());
builder.Services.AddSingleton<PasswordResetTokens>();
builder.Services.AddSingleton<AttemptLimiter>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "ECommerceDemo.Auth";
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Admin/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        // Admin sayfaları müşteri girişine değil, kendi giriş ekranına yönlendirir.
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.Redirect(context.Request.Path.StartsWithSegments("/Admin")
                ? context.RedirectUri.Replace("/Account/Login", "/Admin/Login")
                : context.RedirectUri);
            return Task.CompletedTask;
        };
        options.Events.OnValidatePrincipal = async context =>
        {
            var services = context.HttpContext.RequestServices;
            try
            {
                if (!await AuthHelper.IsSessionValidAsync(services.GetRequiredService<DatabaseContext>(), context.Principal))
                {
                    context.RejectPrincipal();
                }
            }
            catch (Exception ex)
            {
                // Veritabanına ulaşılamadı: bu istek giriş yapılmamış sayılır, çerez silinmez. Hata buradan çıkarsa hata sayfası da açılamaz.
                services.GetRequiredService<ILogger<Program>>().LogError(ex, "Oturum doğrulanamadı.");
                context.RejectPrincipal();
            }
        };
    });
builder.Services.AddAuthorization(options =>
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        // Geliştirme ortamında veritabanı yoksa oluşturulur, eksik migration'lar uygulanır.
        if (app.Environment.IsDevelopment())
        {
            await context.Database.MigrateAsync();
        }

        // Boş bir mağazaya örnek ürünler, kampanyalar ve demo müşteri eklenir.
        if (await SampleData.SeedAsync(context))
        {
            app.Logger.LogInformation("Boş veritabanına örnek veriler yüklendi. Demo müşteri: {Email}", SampleData.DemoCustomerEmail);
        }

        var count = await PasswordHelper.HashPlainTextPasswordsAsync(context);
        if (count > 0) app.Logger.LogInformation("{Count} kullanıcının düz metin şifresi hash'lendi.", count);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Veritabanı hazırlanamadı. Bağlantı ayarını kontrol edin ve migration'ların uygulandığından emin olun.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
            name: "admin",
            pattern: "{area:exists}/{controller=Main}/{action=Index}/{id?}"
          ).RequireAuthorization("AdminPolicy");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
