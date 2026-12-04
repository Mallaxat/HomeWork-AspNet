namespace HomeWork.Task_3.Caching;

public interface ICacheStrategy
{
    Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, ValueTask<T>> factory, CancellationToken ct, string[] tags);
    
    Task InvalidateAsync(string key, CancellationToken ct);

    Task InvalidateByTagAsync(string tag, CancellationToken ct);
}
