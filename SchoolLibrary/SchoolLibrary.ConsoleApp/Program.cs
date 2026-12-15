using ClassLibrary.Services;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data;
using SchoolLibrary.Data.Repositories;
using SchoolLibrary.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Включваме контролерите и изгледите (MVC)
builder.Services.AddControllersWithViews();

// 2. Регистрираме DbContext към SQL Server чрез connection string от appsettings.json
var connectionString = builder.Configuration.GetConnectionString("Library")
                       ?? throw new InvalidOperationException("Connection string 'Library' not found.");

builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(connectionString));

// 3. Регистрираме репозиторитата и услугите
builder.Services.AddScoped<IBookRepository, EfBookRepository>();
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<IGenreRepository, EfGenreRepository>();
builder.Services.AddScoped<GenreService>();
builder.Services.AddScoped<ReaderService>();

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

// 4. Казваме кои адреси към кой контролер водят
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

// 5. Стартираме сървъра
app.Run();