using HomeWork.Task_3.Caching;
using Microsoft.EntityFrameworkCore;

namespace HomeWork.Task_3;

public static class BookApp
{
    public static void Register(WebApplicationBuilder builder)
    {
        // Как в ДЗ9, EF Core работает с MySQL. У задания своя база книг.
        builder.Services.AddDbContext<BookDb>(options =>
            options.UseMySQL(builder.Configuration.GetConnectionString("Books3")!));
        builder.Services.AddSingleton<ICacheStrategy, HybridCacheStrategy>();
        builder.Services.AddScoped<BookService>();
    }

    public static void Map(WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            scope.ServiceProvider.GetRequiredService<BookDb>().Database.EnsureCreated();
        }

        // Группа добавляет префикс задания ко всем его маршрутам.
        var routes = app.MapGroup("/task3");
        routes.MapGet("/books", (BookService service, CancellationToken ct) => service.List(ct));
        routes.MapGet("/books/{id:int}", async (int id, BookService service, CancellationToken ct) =>
        {
            var book = await service.Find(id, ct);
            return book is null ? Results.NotFound() : Results.Ok(book);
        });
        routes.MapPost("/books", async (BookInput input, BookService service, CancellationToken ct) =>
        {
            var book = await service.Create(input, ct);
            return Results.Created($"/task3/books/{book.Id}", book);
        });
        routes.MapPut("/books/{id:int}", async (int id, BookInput input, BookService service, CancellationToken ct) =>
            await service.Update(id, input, ct) ? Results.NoContent() : Results.NotFound());
        routes.MapDelete("/books/{id:int}", async (int id, BookService service, CancellationToken ct) =>
            await service.Delete(id, ct) ? Results.NoContent() : Results.NotFound());
    }
}
