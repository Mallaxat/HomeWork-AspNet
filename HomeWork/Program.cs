using Microsoft.Extensions.Caching.Hybrid;
using Task1 = HomeWork.Task_1.BookApp;
using Task2 = HomeWork.Task_2.BookApp;
using Task3 = HomeWork.Task_3.BookApp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "dz10:";
});
builder.Services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(2),
        LocalCacheExpiration = TimeSpan.FromSeconds(30)
    };
});

Task1.Register(builder);
Task2.Register(builder);
Task3.Register(builder);

var app = builder.Build();
Task1.Map(app);
Task2.Map(app);
Task3.Map(app);
app.Run();
