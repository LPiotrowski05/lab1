using labapp.Data;
using labapp.Filters;
using labapp.Gravity.Data;
using labapp.Infrastructure;
using labapp.Services;
using Microsoft.EntityFrameworkCore;

namespace labapp;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllersWithViews(o => o.Filters.Add<GlobalExceptionFilter>());

        builder.Services.AddDbContext<AppDbContext>(o =>
            o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
        builder.Services.AddScoped<IBookService, BookService>();
        
        builder.Services.AddDbContext<GravityContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Gravity")));
        builder.Services.AddScoped<PublisherReportRepository>();

        builder.Services.AddSingleton<RequestStats>();
        builder.Services.AddScoped<LogActionFilter>();

        var app = builder.Build();
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.MigrateAsync();
        }

        app.UseMiddleware<RequestTimingMiddleware>();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/Home/HttpStatus", "?code={0}");

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthorization();

        app.MapStaticAssets();

        app.MapControllerRoute("archive", "archive/{year:int}/{month:int:range(1,12)}",
            new { controller = "Book", action = "Archive" });

        app.MapControllerRoute("books-by-year", "books/year/{year:int:min(1450)}",
            new { controller = "Book", action = "ByYear" });

        app.MapControllerRoute("books-by-isbn", "books/isbn/{isbn:regex(^\\d{{13}}$)}",
            new { controller = "Book", action = "ByIsbn" });

        app.MapControllerRoute("docs", "docs/{*path}",
            new { controller = "Home", action = "Docs" });

        app.MapAreaControllerRoute("gravity-area", "Gravity", "Gravity/{controller=Books}/{action=Index}/{id?}");

        app.MapControllerRoute("admin-area", "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

        app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}