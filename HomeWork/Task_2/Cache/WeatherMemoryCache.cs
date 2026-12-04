using HomeWork.Task_2.Models;
using Microsoft.Extensions.Caching.Memory;

namespace HomeWork.Task_2.Cache;

public class WeatherMemoryCache(IMemoryCache cache, ILogger<WeatherMemoryCache> logger)
{
    public Task<WeatherForecast?> GetOrCreateAsync(string city, Func<Task<WeatherForecast?>> factory)
    {
        return cache.GetOrCreateAsync($"weather:{city}", async entry =>
        {
            logger.LogInformation("Weather cache miss: {City}", city);
            var forecast = await factory();
            if (forecast is null)
            {
                entry.AbsoluteExpiration = DateTimeOffset.UtcNow;
                return null;
            }

            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30),
                SlidingExpiration = TimeSpan.FromSeconds(10)
            };
            options.RegisterPostEvictionCallback((key, _, reason, _) =>
            {
                logger.LogInformation("Weather cache removed {Key}: {Reason}", key, reason);
            });
            entry.SetOptions(options);
            return forecast;
        });
    }
}
