using Microsoft.Extensions.Caching.Memory;

namespace HomeWork.Cache;

//Помещаем сюда в конструктор готовый лок интерфейс кеширования
public class MyMemoryCache(IMemoryCache cache)
{
    //Создаем кеш и делаем проверку

    public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory)
    {
        //Проверяем есть ли нужные данные в кеше
        if (cache.TryGetValue(key, out T? value))
        {
            return value!;
        }

        //делаем в бд запрос и получаем новое значение
        var newValue = await factory();
        //factory функция которое даст новое значения
        //Добавляем это новое значение в кеш и время жизни
        cache.Set(key, newValue, DateTimeOffset.UtcNow.AddMinutes(15));
        //Возвращаем собственно говоря новые значения
        return newValue;
    }


    //Инвалидируем кеш
    public Task InvalidateAsync(string key)
    {
        cache.Remove(key);
        return Task.CompletedTask;
    }
}
