using Microsoft.EntityFrameworkCore;

namespace HomeWork.Task_1;

public static class BookApp
{
    public static void Register(WebApplicationBuilder builder)
    {
        // Как в ДЗ9, EF Core работает с MySQL. У задания своя база книг.
        builder.Services.AddDbContext<BookDb>(options =>
            options.UseMySQL(builder.Configuration.GetConnectionString("Books1")!));
        builder.Services.AddScoped<BookService>();
    }

    public static void Map(WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            scope.ServiceProvider.GetRequiredService<BookDb>().Database.EnsureCreated();
        }

        // Группа добавляет префикс задания ко всем его маршрутам.
        var routes = app.MapGroup("/task1");
        routes.MapGet("/books", (BookService service, CancellationToken ct) => service.List(ct));
        routes.MapGet("/books/{id:int}", async (int id, BookService service, CancellationToken ct) =>
        {
            var book = await service.Find(id, ct);
            return book is null ? Results.NotFound() : Results.Ok(book);
        });
        // Ручной сброс позволяет повторить проверку промаха кэша.
        routes.MapDelete("/cache/books/{id:int}", async (int id, BookService service, CancellationToken ct) =>
        {
            await service.Clear(id, ct);
            return Results.NoContent();
        });
    }
}
