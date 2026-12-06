using static HomeWork.cache.CacheConfig;
using HomeWork.Repository;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.CacheProperty();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("MySql")
        ?? throw new InvalidOperationException("Configure ConnectionStrings:MySql.")));


var app = builder.Build();

app.UseOutputCache();

app.Map("/Fentesy", (IOutputCacheStore store) =>
{
    return Results.Ok(DateTime.Now.ToFileTimeUtc());

}).CacheOutput("Fentesy");


app.Run();
