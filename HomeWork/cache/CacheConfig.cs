namespace HomeWork.cache;

public static class CacheConfig
{
    public static IServiceCollection CacheProperty(this IServiceCollection service)
    {
        service.AddOutputCache(options =>
        {
            //политика для книг фентези
            options.AddPolicy("Fantasy", policy =>
            {
                policy.Expire(TimeSpan.FromSeconds(5));
                policy.Tag("Fantasy");
                //сортировка по фентези книгами
                policy.SetVaryByQuery("fantasy");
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