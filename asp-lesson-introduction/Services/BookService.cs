using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Mappers;
using asp_lesson_introduction.Repositories;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Caching.Hybrid;

namespace asp_lesson_introduction.Services;

public class BookService(
    IBookRepository repository, HybridCache cache,
    ILogger<BookService> logger, IOutputCacheStore outputCacheStore
) : IBookService {
    
    public async Task<List<BookDto>> ListBooks(CancellationToken ct)
    {
        return await cache.GetOrCreateAsync(Keys.BookListKey, async cancellationToken =>
        {
            logger.LogInformation("Requesting book list from DB");
            
            var books = await repository.FindAll(cancellationToken);

            return books.ToDto(); 
        }, cancellationToken: ct);
    }

    public async Task<BookDto> GetBookById(int id, CancellationToken ct)
    {
        return await cache.GetOrCreateAsync(Keys.BookKey + id, async cancellationToken =>
        {
            logger.LogInformation("Requesting book (Id={Id}) from DB", id);
            
            var book = await repository.FindById(id, cancellationToken);

            return book is null ? throw new KeyNotFoundException($"Book with id '{id}' not found") : book.ToDto();
        }, cancellationToken: ct);
    }

    public async Task<List<BookDto>> ListAuthorBooks(string author, CancellationToken ct)
    {
        var bookList = await ListBooks(ct);

        return bookList
            .Where(book => book.Author.Contains(author, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public async Task<BookDto> CreateBook(BookCreateDto dto, CancellationToken ct)
    {
        var book = await repository.Insert(dto.ToModel(), ct);

        await cache.RemoveAsync(Keys.BookListKey, ct);
        await outputCacheStore.EvictByTagAsync(Keys.BookListPolicyTag, ct);
        
        return book.ToDto();
    }

    public async Task<BookDto> UpdateBook(BookDto dto, CancellationToken ct)
    {
        var book = await repository.Update(dto.ToModel(), ct);

        if (book is null)
        {
            throw new KeyNotFoundException($"Book with id '{dto.Id}' not found");
        }
        
        await cache.RemoveAsync(Keys.BookListKey, ct);
        await cache.RemoveAsync(Keys.BookKey + dto.Id, ct);
        await outputCacheStore.EvictByTagAsync(Keys.BookListPolicyTag, ct);
        
        return book.ToDto();
    }

    public async Task<bool> DeleteBook(int id, CancellationToken ct)
    {
        if (!await repository.DeleteById(id, ct))
        {
            return false;
        }

        await cache.RemoveAsync(Keys.BookListKey, ct);
        await cache.RemoveAsync(Keys.BookKey + id, ct);
        await outputCacheStore.EvictByTagAsync(Keys.BookListPolicyTag, ct);

        return true;
    }
}