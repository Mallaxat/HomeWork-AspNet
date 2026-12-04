using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Task1 = HomeWork.Task_1;
using Task2 = HomeWork.Task_2;
using Task3 = HomeWork.Task_3;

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

// Задание 1
builder.Services.AddDbContext<Task1.BookDb>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("Books1")!));
builder.Services.AddScoped<Task1.BookService>();

// Задание 2
builder.Services.AddDbContext<Task2.BookDb>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("Books2")!));
builder.Services.AddSingleton<Task2.Caching.ICacheStrategy, Task2.Caching.HybridCacheStrategy>();
builder.Services.AddScoped<Task2.BookService>();

// Задание 3
builder.Services.AddDbContext<Task3.BookDb>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("Books3")!));
builder.Services.AddSingleton<Task3.Caching.ICacheStrategy, Task3.Caching.HybridCacheStrategy>();
builder.Services.AddScoped<Task3.BookService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<Task1.BookDb>().Database.EnsureCreated();
    scope.ServiceProvider.GetRequiredService<Task2.BookDb>().Database.EnsureCreated();
    scope.ServiceProvider.GetRequiredService<Task3.BookDb>().Database.EnsureCreated();
}

// Задание 1
app.MapGet("/task1/books", (Task1.BookService service, CancellationToken ct) => service.List(ct));
app.MapGet("/task1/books/{id:int}", async (int id, Task1.BookService service, CancellationToken ct) =>
{
    var book = await service.Find(id, ct);
    return book is null ? Results.NotFound() : Results.Ok(book);
});


// Задание 2
app.MapGet("/task2/books", (Task2.BookService service, CancellationToken ct) => service.List(ct));
app.MapGet("/task2/books/{id:int}", async (int id, Task2.BookService service, CancellationToken ct) =>
{
    var book = await service.Find(id, ct);
    return book is null ? Results.NotFound() : Results.Ok(book);
});

// Задание 3
app.MapGet("/task3/books", (Task3.BookService service, CancellationToken ct) => service.List(ct));
app.MapGet("/task3/books/{id:int}", async (int id, Task3.BookService service, CancellationToken ct) =>
{
    var book = await service.Find(id, ct);
    return book is null ? Results.NotFound() : Results.Ok(book);
});
app.MapPost("/task3/books", async (Task3.BookInput input, Task3.BookService service, CancellationToken ct) =>
{
    var book = await service.Create(input, ct);
    return Results.Created($"/task3/books/{book.Id}", book);
});
app.MapPut("/task3/books/{id:int}", async (int id, Task3.BookInput input, Task3.BookService service, CancellationToken ct) =>
    await service.Update(id, input, ct) ? Results.NoContent() : Results.NotFound());
app.MapDelete("/task3/books/{id:int}", async (int id, Task3.BookService service, CancellationToken ct) =>
    await service.Delete(id, ct) ? Results.NoContent() : Results.NotFound());

app.Run();
