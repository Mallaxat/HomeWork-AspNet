using asp_lesson_introduction;
using asp_lesson_introduction.Checks;
using asp_lesson_introduction.Data;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

var checkCrud = args.Contains("--check-crud");
var builder = WebApplication.CreateBuilder(args.Where(arg => arg != "--check-crud").ToArray());

// Сохраняем базу данных из предыдущего домашнего задания.
var connectionString = checkCrud
    ? new SqliteConnectionStringBuilder
    {
        DataSource = Path.Combine(Path.GetTempPath(), $"articles-crud-{Guid.NewGuid():N}.db"),
        Pooling = false
    }.ToString()
    : builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Не задана строка подключения к БД");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "ArticleService";
});

builder.Services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        LocalCacheExpiration = TimeSpan.FromMinutes(2),
        Expiration = TimeSpan.FromMinutes(10)
    };
});

builder.Services.AddScoped<IArticleRepository, ArticleRepository>();
builder.Services.AddScoped<IArticleService, ArticleService>();

builder.Services.AddOutputCache(options =>
{
    options.AddPolicy(Keys.ListHtmlPolicy, policy => policy
        .Expire(TimeSpan.FromMinutes(1)).Tag(Keys.ArticleTag));
    options.AddPolicy(Keys.DetailsHtmlPolicy, policy => policy
        .Expire(TimeSpan.FromMinutes(1)).SetVaryByRouteValue("id").Tag(Keys.ArticleTag));
    options.AddPolicy(Keys.ListApiPolicy, policy => policy
        .Expire(TimeSpan.FromSeconds(30)).Tag(Keys.ArticleTag));
    options.AddPolicy(Keys.DetailsApiPolicy, policy => policy
        .Expire(TimeSpan.FromSeconds(30)).SetVaryByRouteValue("id").Tag(Keys.ArticleTag));
});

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
    app.UseRouting();
    app.UseOutputCache();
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
