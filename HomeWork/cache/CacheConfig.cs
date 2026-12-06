namespace HomeWork.cache;

public static class CacheConfig
{
    public static IServiceCollection CacheProperty(this IServiceCollection service)
    {
        service.AddOutputCache(options =>
        {
            //политика для книг фентези
            options.AddPolicy("Fentesy", policy =>
            {
                policy.Expire(TimeSpan.FromSeconds(5));
                policy.Tag("Fentesy");
                //сортировка по фентези книгами
                policy.SetVaryByQuery("fentesy");
            });
            options.AddPolicy("Detective", policy =>
            {
                policy.Expire(TimeSpan.FromSeconds(30));
                policy.Tag("Detective");
                //сортировка по фентези книгами
                policy.SetVaryByQuery("detective");
            });
        });
        return service;
    }
}