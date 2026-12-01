using HomeWork.Cache;
using HomeWork.Db;
using HomeWork.DTO;
using HomeWork.Mapper;
using HomeWork.Models;
using HomeWork.Repository;
using HomeWork.Services;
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


app.Run();
