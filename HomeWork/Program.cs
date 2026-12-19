using asp_lesson_introduction.Checks;
using asp_lesson_introduction.Data;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var checkCrud = args.Contains("--check-crud");
var builder = WebApplication.CreateBuilder(args.Where(arg => arg != "--check-crud").ToArray());

// Для проверки используется отдельная временная БД.
var connectionString = checkCrud
    ? new SqliteConnectionStringBuilder
    {
        DataSource = Path.Combine(Path.GetTempPath(), $"articles-crud-{Guid.NewGuid():N}.db"),
        Pooling = false
    }.ToString()
    : builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Не задана строка подключения к БД");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<IArticleRepository, ArticleRepository>();
builder.Services.AddScoped<IArticleService, ArticleService>();
builder.Services.AddControllersWithViews();

await using var app = builder.Build();

try
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.EnsureCreatedAsync();
    }

    app.UseStaticFiles();
    app.MapGet("/", () => Results.Redirect("/articles"));
    app.MapControllers();

    if (checkCrud)
    {
        await ArticleCrudCheck.Run(app.Services);
    }
    else
    {
        await app.RunAsync();
    }
}
finally
{
    if (checkCrud)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.EnsureDeletedAsync();
    }
}
