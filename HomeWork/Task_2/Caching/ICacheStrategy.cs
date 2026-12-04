namespace HomeWork.Task_2.Caching;

public interface ICacheStrategy
{
    Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, ValueTask<T>> factory, CancellationToken ct);
    
    Task InvalidateAsync(string key, CancellationToken ct);
}