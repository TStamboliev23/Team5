using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data;
using SchoolLibrary.Data.Repositories;
using SchoolLibrary.Services;
using ClassLibrary.Services;
var builder = WebApplication.CreateBuilder(args);

// 1. Включваме контролерите и изгледите (MVC)
builder.Services.AddControllersWithViews();

// 2. Регистрираме DbContext (това липсваше!)
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlite("Data Source=library.db"));

// 3. Регистрираме нашите класове
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();
builder.Services.AddSingleton(sp => new BookService(sp.GetRequiredService<IBookRepository>()));
builder.Services.AddScoped<IGenreRepository, EfGenreRepository>();
builder.Services.AddScoped<GenreService>();

var app = builder.Build();

// 4. Създаваме базата данни и таблиците автоматично при старт
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    db.Database.EnsureCreated();
}

// 5. Казваме кои адреси към кой контролер водят
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

// 6. Стартираме сървъра
app.Run();