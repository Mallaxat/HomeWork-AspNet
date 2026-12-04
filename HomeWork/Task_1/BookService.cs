using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;

namespace HomeWork.Task_1;

public class BookService(BookDb db, IDistributedCache cache, ILogger<BookService> logger)
{
    public Task<List<Book>> List(CancellationToken ct) =>
        Read("task1:books", token => db.Books.ToListAsync(token), ct);

    public Task<Book?> Find(int id, CancellationToken ct) =>
        Read($"task1:books:{id}", token => db.Books.FirstOrDefaultAsync(book => book.Id == id, token), ct);

    private async Task<T> Read<T>(string key, Func<CancellationToken, Task<T>> load, CancellationToken ct)
    {
        var json = await cache.GetStringAsync(key, ct);
        if (json is not null)
        {
            logger.LogInformation("Cache hit (Redis): {Key}", key);
            return JsonSerializer.Deserialize<T>(json)!;
        }

        logger.LogInformation("Cache miss (Redis), reading database: {Key}", key);
        var value = await load(ct);
        if (value is not null)
        {
            await cache.SetStringAsync(key, JsonSerializer.Serialize(value), new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                // Чтение продлевает скользящий срок, но только до абсолютного предела.
                SlidingExpiration = TimeSpan.FromMinutes(1)
            }, ct);
        }

        return value;
    }

    public async Task Clear(int id, CancellationToken ct)
    {
        await cache.RemoveAsync("task1:books", ct);
        await cache.RemoveAsync($"task1:books:{id}", ct);
    }
}
