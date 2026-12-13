using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Storages;
using OnlineShop.DB.Postgres;
using OnlineShop.DB.Postgres.Interface;
using OnlineShop.DB.Postgres.Models;
using OnlineShop.DB.Postgres.Storages;
using OnlineShopWebApplication.Helpers;
using OnlineShopWebApplication.Storages;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

//  онфигураци€ Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("Logs/log.json")
    .CreateLogger();

// ѕодключение Serilog в качестве службы логировани€ по умолчанию
builder.Host.UseSerilog();

string connection = builder.Configuration.GetConnectionString("Online_Shop");

builder.Services.AddDbContext<DatabaseContext>(options => options.UseNpgsql(connection));

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// Buy services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<DatabaseContext>();

// настройка cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromHours(8); //врем€ жизни
    options.LoginPath = "/Account/Authorization"; //куда логинитьс€, если нет доступа
    options.LogoutPath = "/Account/Logout"; //что вызываетс€ при выходе пользовател€
    options.Cookie = new CookieBuilder
    {
        IsEssential = true //в каждом запросе должны быть 
    };
    options.Cookie.HttpOnly = true;  // запрещает доступ к куки через JavaScript (защита от XSS)
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;  // передавать куки только по HTTPS
    options.Cookie.SameSite = SameSiteMode.Strict;  // защита от CSRF-атак
});

builder.Services.AddTransient<IBasketStorage, BasketDBStorage>();

builder.Services.AddTransient<IProductsStorage, ProductsDBStorage>();

builder.Services.AddTransient<IOrderStorage ,OrderDBStorage>();

builder.Services.AddTransient<ICompareStorage, CompareDBStorage>();

builder.Services.AddSingleton<IRolesStorage, RolesStorage>();

builder.Services.AddSingleton<IUserStorage, UserStorage>();

builder.Services.AddTransient<IFavoriteStorage, FavoriteDBStorage>();

builder.Services.AddTransient<IUserService, UserService>();

builder.Services.AddTransient<ImagesProvider>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
    context.Database.Migrate();  // ѕрименить все миграции

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    IdentityInitializer.Initialize(userManager, roleManager);
}

app.UseSerilogRequestLogging();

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
    name: "MyArea",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
