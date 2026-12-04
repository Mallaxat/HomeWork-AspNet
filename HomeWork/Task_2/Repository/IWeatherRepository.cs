using HomeWork.Task_2.Models;

namespace HomeWork.Task_2.Repository;

public interface IWeatherRepository
{
    Task<WeatherForecast?> GetByCity(string city);
    Task<WeatherForecast?> Add(WeatherForecast forecast);
}
