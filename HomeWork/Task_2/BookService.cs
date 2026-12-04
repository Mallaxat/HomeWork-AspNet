using Microsoft.EntityFrameworkCore;
using HomeWork.Task_2.Caching;

namespace HomeWork.Task_2;

public class BookService(BookDb db, ICacheStrategy cache)
{
    public Task<List<Book>> List(CancellationToken ct) =>
        cache.GetOrCreateAsync<List<Book>>("task2:books", async token => await db.Books.ToListAsync(token),
            ct);

    public Task<Book?> Find(int id, CancellationToken ct) =>
        cache.GetOrCreateAsync<Book?>($"task2:books:{id}",
            async token => await db.Books.FirstOrDefaultAsync(book => book.Id == id, token),
            ct);
}
