using OnlineBookStore.Filters;
using OnlineBookStore.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add MVC
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
});

// Add Razor Pages
builder.Services.AddRazorPages();

// Add Session
builder.Services.AddSession();

// Dependency Injection
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<GlobalExceptionFilter>();

var app = builder.Build();

// Middleware
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

// Custom Route
app.MapControllerRoute(
    name: "bookDetails",
    pattern: "book/details/{id:int}",
    defaults: new { controller = "Books", action = "Details" });

// Default Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

// Razor Pages
app.MapRazorPages();

app.Run();
