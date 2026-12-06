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

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("MySql")
        ?? throw new InvalidOperationException("Configure ConnectionStrings:MySql.")));

builder.Services.AddScoped<IServiceRepository, EfServiceRepository>();
builder.Services.AddScoped<BookServise>();


var app = builder.Build();

app.UseOutputCache();

app.Map("/Fantasy", (IOutputCacheStore store) =>
{
    return Results.Ok(DateTime.Now.ToFileTimeUtc());

}).CacheOutput("Fantasy");

app.MapGet("/health/mysql", async (AppDbContext context, CancellationToken ct) =>
    await context.Database.CanConnectAsync(ct)
        ? Results.Ok()
        : Results.StatusCode(StatusCodes.Status503ServiceUnavailable));

app.MapGet("/books", async (BookServise service, CancellationToken ct) =>
    Results.Ok(await service.GetAllAsync(ct)));

app.MapGet("/books/{id:int}", async (int id, BookServise service, CancellationToken ct) =>
{
    var book = await service.GetByIdAsync(id, ct);
    return book is null ? Results.NotFound() : Results.Ok(book);
});

app.MapPost("/books", CreateBookAsync);
app.MapPost("/book", CreateBookAsync);

app.Run();

static async Task<IResult> CreateBookAsync(BookServise service, CreateDTObook dto, CancellationToken ct)
{
    var book = await service.CreateBook(dto, ct);
    return Results.Created($"/books/{book.Id}", book);
}
