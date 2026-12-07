using HomeWork.Models;
using static HomeWork.cache.CacheConfig;
using HomeWork.Repository;
using HomeWork.Service;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.CacheProperty();

//Это к базе
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("MySql")
        ?? throw new InvalidOperationException("Configure ConnectionStrings:MySql.")));

builder.Services.AddScoped<IServiceRepository, EfServiceRepository>();
builder.Services.AddScoped<BookServise>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();
app.UseOutputCache();
app.MapControllers();

app.Run();
