using Microsoft.Extensions.Caching.Memory;

namespace HomeWork.Task_3.Cache;

public class BookCatalogCache(ILogger<BookCatalogCache> logger) : IDisposable
{
    public const string ListKey = "bookslist";
    private readonly MemoryCache cache = new(new MemoryCacheOptions { SizeLimit = 100 });
    private readonly SemaphoreSlim gate = new(1, 1);

    public static string BookKey(int id) => $"books:{id}";

    public Task<T> GetOrCreateAsync<T>(string key, CacheItemPriority priority, Func<Task<T>> factory)
    {
        return RunAsync(async () =>
        {
            if (cache.TryGetValue<T>(key, out var value))
            {
                logger.LogInformation("Cache hit: {Key}", key);
                return value!;
            }

            logger.LogInformation("Cache miss: {Key}", key);
            var newValue = await factory();
            if (newValue is not null)
            {
                var options = new MemoryCacheEntryOptions()
                    .SetSize(1)
                    .SetPriority(priority)
                    .SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
                cache.Set(key, newValue, options);
            }

            return newValue;
        });
    }

    // Запись в БД и удаление из кэша идут подряд, пока GET ждёт.
    public async Task<T> RunAsync<T>(Func<Task<T>> action)
    {
        await gate.WaitAsync();
        try
        {
            return await action();
        }
        finally
        {
            gate.Release();
        }
    }

    public void Invalidate(int id)
    {
        logger.LogInformation("Invalidate: {ListKey}, {BookKey}", ListKey, BookKey(id));
        cache.Remove(ListKey);
        cache.Remove(BookKey(id));
    }

    public void Dispose()
    {
        cache.Dispose();
        gate.Dispose();
    }
}
