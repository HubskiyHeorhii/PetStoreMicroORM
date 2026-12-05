
var builder = WebApplication.CreateBuilder(args);

// Реєстрація MVC
builder.Services.AddControllersWithViews();

// Підключення сервісів та репозиторіїв
// Додамо їх до DI на наступному етапі.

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

// Маршрут за замовчуванням
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
