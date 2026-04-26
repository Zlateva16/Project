using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;


using Project.Models;

var builder = WebApplication.CreateBuilder(args);

// Конфигуриране на връзката с MySQL базата данни чрез Pomelo Entity Framework Core драйвер
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Настройка на Identity системата за автентикация с разширения потребителски модел ApplicationUser
builder.Services.AddDefaultIdentity<ApplicationUser>(options => {
    options.SignIn.RequireConfirmedAccount = false; // Опростяване на регистрацията за целите на проекта
    options.Password.RequiredLength = 6;            // Базови изисквания за сигурност на паролата
})
    .AddRoles<IdentityRole>() // Включване на поддръжка за роли (Admin, Restaurateur, User)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Регистриране на услугите за MVC архитектурата (Контролери и Изгледи)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Автоматично генериране на системните роли при стартиране на приложението (Seeding)
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roles = { "Admin", "User" };
    foreach (var role in roles)
    {
        // Проверка дали ролята съществува, за да не се дублира при всяко стартиране
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }
    // Проверка дали админът вече съществува
    var adminUser = await userManager.FindByEmailAsync("admin@admin.com");

    if (adminUser == null)
    {
        var admin = new ApplicationUser
        {
            UserName = "admin@admin.com",
            Email = "admin@admin.com",
            FirstName = "System",
            LastName = "Administrator",
            EmailConfirmed = true // Маркираме го като потвърден
        };

        // Създаваме админа с парола (смени я след първия вход!)
        var createPowerUser = await userManager.CreateAsync(admin, "Admin123!");

        if (createPowerUser.Succeeded)
        {
            // Присвояваме ролята "Admin"
            await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}

// Конфигуриране на HTTP конвейера (Middleware)
app.UseStaticFiles();   // Позволява достъп до изображения, CSS и JS в wwwroot
app.UseRouting();       // Активира маршрутизацията на заявките

app.UseAuthentication(); // Проверка на самоличността на потребителя (кой е той)
app.UseAuthorization();  // Проверка на правата за достъп (какво може да прави според ролята)

// Дефиниране на стандартния маршрут на приложението
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Активиране на Razor Pages, необходими за Identity страниците (Login/Register)
app.MapRazorPages();

app.Run();