using Microsoft.EntityFrameworkCore;
using PixellterMedia.Data;

var builder = WebApplication.CreateBuilder(args);

// DbContext'i ekle
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "hakkimizda",
    pattern: "hakkimizda",
    defaults: new { controller = "About", action = "Index" });

app.MapControllerRoute(
    name: "hizmetlerimiz",
    pattern: "hizmetlerimiz",
    defaults: new { controller = "Services", action = "Index" });

app.MapControllerRoute(
    name: "iletisim",
    pattern: "iletisim",
    defaults: new { controller = "Contact", action = "Index" });

app.MapControllerRoute(
    name: "reklam-yonetimi",
    pattern: "reklam-yonetimi",
    defaults: new { controller = "AdvertisingManagement", action = "Index" });

app.MapControllerRoute(
    name: "sosyal-medya-danismanligi",
    pattern: "sosyal-medya-danismanligi",
    defaults: new { controller = "ManagmentSocialMedi", action = "Index" });

app.MapControllerRoute(
    name: "sosyal-medya-yonetimi",
    pattern: "sosyal-medya-yonetimi",
    defaults: new { controller = "SocialMedia", action = "Index" });

app.MapControllerRoute(
    name: "video-edit",
    pattern: "video-edit",
    defaults: new { controller = "VideoEdit", action = "Index" });

app.MapControllerRoute(
    name: "video-cekim",
    pattern: "video-cekim-hizmetleri",
    defaults: new { controller = "videoShooting", action = "Index" });

app.MapControllerRoute(
    name: "web-site-kurulumu",
    pattern: "web-site-kurulumu",
    defaults: new { controller = "WebSiteSetup", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();