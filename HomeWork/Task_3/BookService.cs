using Microsoft.EntityFrameworkCore;
using HomeWork.Task_3.Caching;

namespace HomeWork.Task_3;

public class BookService(BookDb db, ICacheStrategy cache)
{
    // Тег объединяет список и карточки для общей инвалидации.
    private const string CatalogTag = "dz10:3:catalog";

    public Task<List<Book>> List(CancellationToken ct) =>
        cache.GetOrCreateAsync<List<Book>>("task3:books", async token => await db.Books.ToListAsync(token),
            ct, [CatalogTag]);

    public Task<Book?> Find(int id, CancellationToken ct) =>
        cache.GetOrCreateAsync<Book?>($"task3:books:{id}",
            async token => await db.Books.FirstOrDefaultAsync(book => book.Id == id, token),
            ct, [CatalogTag]);

    public async Task<Book> Create(BookInput input, CancellationToken ct)
    {
        var book = new Book { Name = input.Name, Autor = input.Autor, Count = input.Count };
        db.Books.Add(book);
        await Save(book, ct);
        return book;
    }

    public async Task<bool> Update(int id, BookInput input, CancellationToken ct)
    {
        var book = await db.Books.FirstOrDefaultAsync(item => item.Id == id, ct);
        if (book is null) return false;

        book.Name = input.Name;
        book.Autor = input.Autor;
        book.Count = input.Count;
        await Save(book, ct);
        return true;
    }

    public async Task<bool> Delete(int id, CancellationToken ct)
    {
        var book = await db.Books.FirstOrDefaultAsync(item => item.Id == id, ct);
        if (book is null) return false;

        db.Books.Remove(book);
        await Save(book, ct);
        return true;
    }

    private async Task Save(Book book, CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
        // После записи завершаем сброс даже при отключении клиента.
        await cache.InvalidateAsync($"task3:books:{book.Id}", CancellationToken.None);
        // Записи с этим тегом считаются устаревшими при следующем чтении.
        await cache.InvalidateByTagAsync(CatalogTag, CancellationToken.None);
    }
}
