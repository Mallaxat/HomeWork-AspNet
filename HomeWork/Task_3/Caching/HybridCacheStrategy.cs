using Microsoft.Extensions.Caching.Hybrid;

namespace HomeWork.Task_3.Caching;

public class HybridCacheStrategy(HybridCache cache, ILogger<HybridCacheStrategy> logger) : ICacheStrategy
{
    public async Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, ValueTask<T>> factory, CancellationToken ct, string[] tags)
    {
        return await cache.GetOrCreateAsync(key, factory, tags: tags, cancellationToken: ct);
    }

    public async Task InvalidateAsync(string key, CancellationToken ct)
    {
        logger.LogInformation("Invalidate: {Key}", key);

        await cache.RemoveAsync(key, ct);
    }

    // Тег позволяет сбросить кэш всего каталога после изменения книги.
    public async Task InvalidateByTagAsync(string tag, CancellationToken ct)
    {
        logger.LogInformation("Invalidate tag: {Tag}", tag);
        await cache.RemoveByTagAsync(tag, ct);
    }
}
