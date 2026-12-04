using HomeWork.Cache;
using HomeWork.Db;
using HomeWork.DTO;
using HomeWork.Mapper;
using HomeWork.Models;
using HomeWork.Repository;
using HomeWork.Services;
using HomeWork.Task_2.Cache;
using HomeWork.Task_2.Db;
using HomeWork.Task_2.Models;
using HomeWork.Task_2.Repository;
using HomeWork.Task_2.Services;
using HomeWork.Task_3.Cache;
using HomeWork.Task_3.Db;
using HomeWork.Task_3.Models;
using HomeWork.Task_3.Repository;
using HomeWork.Task_3.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var mysqlConnectionString = builder.Configuration.GetConnectionString("MySQL");
    options.UseMySQL(mysqlConnectionString);
});
builder.Services.AddScoped<IBookRepository,EfBookRepository>();
builder.Services.AddScoped<BookDto>();
builder.Services.AddScoped<BookCreateDto>();
builder.Services.AddScoped<BookServ>();
builder.Services.AddSingleton<MyMemoryCache>();
builder.Services.AddMemoryCache();

// Task_2
builder.Services.AddDbContext<WeatherDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("MySQL")
        ?? throw new InvalidOperationException("Не задана строка подключения MySQL.");
    options.UseMySQL(connectionString);
});
builder.Services.AddSingleton<WeatherMemoryCache>();
builder.Services.AddScoped<IWeatherRepository, EfWeatherRepository>();
builder.Services.AddScoped<WeatherService>();

// Task_3
builder.Services.AddDbContext<BookCatalogDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("MySQL")
        ?? throw new InvalidOperationException("Не задана строка подключения MySQL.");
    options.UseMySQL(connectionString);
});
builder.Services.AddScoped<IBookCatalogRepository, EfBookCatalogRepository>();
builder.Services.AddSingleton<BookCatalogCache>();
builder.Services.AddScoped<BookCatalogService>();

var app = builder.Build();

app.MapGet("/books/{id}", async context =>
{
    //Нужно достать айдишник
    int id=Convert.ToInt32(context.Request.RouteValues["id"]);
    var service = context.RequestServices.GetRequiredService<BookServ>();

    var books = await service.GetById(id);

    await context.Response.WriteAsJsonAsync(books);
});
app.MapGet("/books", async context =>
{
    var service = context.RequestServices.GetRequiredService<BookServ>();

    var books = await service.GetAll();

    await context.Response.WriteAsJsonAsync(books);
});

app.MapPost("/books/create", async context =>
{
    var book = await context.Request.ReadFromJsonAsync<BookCreateDto>();
    if (book is null)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    var service = context.RequestServices.GetRequiredService<BookServ>();
    var createdBook = await service.Add(book);

    await Results.Created($"/books/{createdBook.Id}", createdBook).ExecuteAsync(context);
});

app.MapDelete("/books/delete/{id:int}", async context =>
{
    int id = Convert.ToInt32(context.Request.RouteValues["id"]);
    var service = context.RequestServices.GetRequiredService<BookServ>();

    var deleted = await service.Delete(id);

    if (!deleted)
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }

    var books = await service.GetAll();
    await context.Response.WriteAsJsonAsync(books);
});

app.MapGet("/", () => "Hello World!");


// Task_2
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WeatherDbContext>();
}

app.MapGet("/weather/{city}", async (string city, WeatherService service) =>
{
    var forecast = await service.GetByCity(city);
    return forecast is null ? Results.NotFound() : Results.Ok(forecast);
});

app.MapPost("/weather", async (WeatherForecast forecast, WeatherService service) =>
{
    if (string.IsNullOrWhiteSpace(forecast.City) || forecast.City.Trim().Length > 100 ||
        forecast.Date == default || forecast.Summary is null || forecast.Summary.Length > 200)
        return Results.BadRequest("Укажите город, дату и описание до 200 символов.");

    var created = await service.Add(forecast);
    return created is null
        ? Results.Conflict("Для этого города уже есть прогноз.")
        : Results.Created($"/weather/{Uri.EscapeDataString(created.City)}", created);
});

// Task_3
// Эти GET-обработчики имеют приоритет на адресах, которые уже используются в Task_1.
app.MapGet("/books", async (BookCatalogService service) =>
{
    return Results.Ok(await service.GetAll());
}).WithOrder(-1);

app.MapGet("/books/{id:int}", async (int id, BookCatalogService service) =>
{
    var book = await service.GetById(id);
    return book is null ? Results.NotFound() : Results.Ok(book);
}).WithOrder(-1);

app.MapPost("/books", async (CatalogBookInput dto, BookCatalogService service) =>
{
    if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Autor) || dto.Count < 0)
        return Results.BadRequest("Укажите название, автора и количество от нуля.");

    var book = await service.Add(dto);
    return Results.Created($"/books/{book.Id}", book);
});

app.MapPut("/books/{id:int}", async (int id, CatalogBookInput dto, BookCatalogService service) =>
{
    if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Autor) || dto.Count < 0)
        return Results.BadRequest("Укажите название, автора и количество от нуля.");

    var book = await service.Update(id, dto);
    return book is null ? Results.NotFound() : Results.Ok(book);
});

app.MapDelete("/books/{id:int}", async (int id, BookCatalogService service) =>
{
    return await service.Delete(id) ? Results.NoContent() : Results.NotFound();
});

app.Run();
