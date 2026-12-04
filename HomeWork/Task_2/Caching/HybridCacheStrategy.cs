using Microsoft.Extensions.Caching.Hybrid;

namespace HomeWork.Task_2.Caching;

public class HybridCacheStrategy(HybridCache cache, ILogger<HybridCacheStrategy> logger) : ICacheStrategy
{
    public async Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, ValueTask<T>> factory, CancellationToken ct)
    {
        return await cache.GetOrCreateAsync(key, factory, cancellationToken: ct);
    }

    public async Task InvalidateAsync(string key, CancellationToken ct)
    {
        logger.LogInformation("Invalidate: {Key}", key);

        await cache.RemoveAsync(key, ct);
    }
}