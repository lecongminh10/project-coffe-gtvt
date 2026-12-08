using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using BaiTapLon.Data;
using BaiTapLon.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Add MySQL DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<CoffeeShopDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. Add Session support
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".CoffeeShop.Session";
});

// 3. Add Cookie Authentication & Authorization
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        options.Cookie.Name = ".CoffeeShop.AuthCookie";
    });

// 4. Add MVC Controllers with Views & API
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<InventoryService>();

// Hỗ trợ hiển thị tiếng Việt UTF-8 chuẩn trong Razor View
builder.Services.AddSingleton(System.Text.Encodings.Web.HtmlEncoder.Create(System.Text.Unicode.UnicodeRanges.All));

var app = builder.Build();

// Auto-create database & tables on startup if not exist
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<CoffeeShopDbContext>();
        db.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Lỗi khởi tạo cơ sở dữ liệu MySQL.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Compatibility for existing databases/API clients that still use the old .jpg
// product paths. The bundled product artwork is SVG, so rewrite to the real file.
app.Use(async (context, next) =>
{
    var requestPath = context.Request.Path.Value;
    if (!string.IsNullOrEmpty(requestPath) &&
        context.Request.Path.StartsWithSegments("/images/products") &&
        requestPath.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
    {
        var svgRequestPath = $"{requestPath[..^4]}.svg";
        var svgFilePath = Path.Combine(
            app.Environment.WebRootPath,
            svgRequestPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

        if (File.Exists(svgFilePath))
        {
            context.Request.Path = svgRequestPath;
        }
    }

    await next();
});

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

// Area routing for Admin
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// Default routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Map attribute routed API controllers
app.MapControllers();

app.Run();
