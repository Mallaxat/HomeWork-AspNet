using HomeWork.Task_2.Cache;
using HomeWork.Task_2.Models;
using HomeWork.Task_2.Repository;

namespace HomeWork.Task_2.Services;

public class WeatherService(IWeatherRepository repository, WeatherMemoryCache cache)
{
    public Task<WeatherForecast?> GetByCity(string city)
    {
        city = city.Trim().ToLowerInvariant();
        return cache.GetOrCreateAsync(city, () => repository.GetByCity(city));
    }

    public Task<WeatherForecast?> Add(WeatherForecast forecast)
    {
        forecast.City = forecast.City.Trim().ToLowerInvariant();
        forecast.Date = forecast.Date.Date;
        return repository.Add(forecast);
    }
}
