using System.Text;
using asp_lesson_introduction;
using asp_lesson_introduction.Configurations;
using asp_lesson_introduction.Db;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Security;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JwtConfiguration>(builder.Configuration.GetSection("Jwt"));

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(
    builder.Configuration.GetConnectionString("Postgres")
));

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "BookService";
});
builder.Services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        LocalCacheExpiration = TimeSpan.FromMinutes(2),
        Expiration = TimeSpan.FromMinutes(10)
    };
});

builder.Services.AddScoped<IBookRepository, EfBookRepository>();
builder.Services.AddScoped<IBookService, BookService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

builder.Services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();

builder.Services.AddOutputCache(options =>
{
    options.AddPolicy(Keys.BookListHtmlPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromMinutes(1))
            .SetVaryByQuery("author")
            .Tag(Keys.BookListPolicyTag, Keys.HtmlPolicyTag);
    });
    options.AddPolicy(Keys.BookListApiPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromSeconds(30))
            .SetVaryByQuery("author")
            .Tag(Keys.BookListPolicyTag, Keys.ApiPolicyTag);
    });
    options.AddPolicy(Keys.BookHtmlPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromMinutes(1))
            .SetVaryByRouteValue("id")
            .Tag(Keys.HtmlPolicyTag);
    });
    options.AddPolicy(Keys.BookApiPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromSeconds(30))
            .SetVaryByRouteValue("id")
            .Tag(Keys.ApiPolicyTag);
    });
});

builder.Services.AddControllersWithViews();

builder.Services
    .AddAuthentication()
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = builder.Configuration["Jwt:Issuer"]!,
            ValidAudience = builder.Configuration["Jwt:Audience"]!,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!))
        };
    })
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/accessdenied";
        
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        
        options.Cookie.Name = "BookApp.Auth";
        options.Cookie.HttpOnly = true;
    });
builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
}

app.UseAuthentication();
app.UseAuthorization();

app.UseOutputCache();
app.MapStaticAssets();
app.MapControllers();

app.Run();