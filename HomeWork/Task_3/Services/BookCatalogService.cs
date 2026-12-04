using HomeWork.Task_3.Cache;
using HomeWork.Task_3.Models;
using HomeWork.Task_3.Repository;
using Microsoft.Extensions.Caching.Memory;

namespace HomeWork.Task_3.Services;

public class BookCatalogService(IBookCatalogRepository repository, BookCatalogCache cache)
{
    public Task<List<CatalogBook>> GetAll()
    {
        return cache.GetOrCreateAsync(BookCatalogCache.ListKey, CacheItemPriority.High, repository.GetAll);
    }

    public Task<CatalogBook?> GetById(int id)
    {
        return cache.GetOrCreateAsync(BookCatalogCache.BookKey(id), CacheItemPriority.Normal,
            () => repository.GetById(id));
    }

    public Task<CatalogBook> Add(CatalogBookInput input)
    {
        return cache.RunAsync(async () =>
        {
            var book = await repository.Add(input);
            cache.Invalidate(book.Id);
            return book;
        });
    }

    public Task<CatalogBook?> Update(int id, CatalogBookInput input)
    {
        return cache.RunAsync(async () =>
        {
            var book = await repository.Update(id, input);
            if (book is not null) cache.Invalidate(id);
            return book;
        });
    }

    public Task<bool> Delete(int id)
    {
        return cache.RunAsync(async () =>
        {
            bool deleted = await repository.Delete(id);
            if (deleted) cache.Invalidate(id);
            return deleted;
        });
    }
}
