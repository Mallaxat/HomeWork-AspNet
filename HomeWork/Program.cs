using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.IdentityModel.Tokens;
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
builder.Services.AddScoped<AuthenticationService>();

builder.Services.AddOutputCache(options =>
{
    options.AddPolicy(Keys.ListHtmlPolicy, policy => policy
        .Expire(TimeSpan.FromMinutes(1)).Tag(Keys.ArticleTag));
    options.AddPolicy(Keys.DetailsHtmlPolicy, policy => policy
        .Expire(TimeSpan.FromMinutes(1)).SetVaryByRouteValue("id").Tag(Keys.ArticleTag));
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"]!,
        ValidateAudience = true,
        ValidAudience = builder.Configuration["JWT:Audience"]!,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!)),
        ClockSkew = TimeSpan.Zero
    };
}).AddCookie(options =>
{
    options.LoginPath = "/account/login";
    options.Cookie.Name = builder.Configuration["Cookie:Name"]!;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(
        builder.Configuration.GetValue<int>("Cookie:ExpireTimeSpanMinutes"));
    options.SlidingExpiration = builder.Configuration.GetValue<bool>("Cookie:SlidingExpiration");
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

builder.Services.AddAuthorization();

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
    app.UseAuthentication();
    app.UseAuthorization();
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
