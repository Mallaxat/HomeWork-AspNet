namespace HomeWork.cache;

public static class CacheConfig
{
    public static IServiceCollection CacheProperty(this IServiceCollection service)
    {
        service.AddOutputCache(options =>
        {
            //политика для книг фентези
            options.AddPolicy("FantasyCache", policy =>
            {
                policy.Expire(TimeSpan.FromSeconds(5));
                policy.Tag("Fantasy");
                //сортировка по фентези книгами
                policy.SetVaryByQuery("fantasy");
            });
            options.AddPolicy("DetectiveCache", policy =>
            {
                policy.Expire(TimeSpan.FromSeconds(10));
                policy.Tag("Detective");
                policy.SetVaryByQuery("detective");
            });
            options.AddBasePolicy( policy =>
            {
                policy.Expire(TimeSpan.FromSeconds(15));
                policy.Tag("Base");
            });
            
        });
        return service;
    }
}