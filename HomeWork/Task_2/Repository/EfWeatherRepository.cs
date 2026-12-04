using HomeWork.Task_2.Db;
using HomeWork.Task_2.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace HomeWork.Task_2.Repository;

public class EfWeatherRepository(WeatherDbContext context) : IWeatherRepository
{
    public async Task<WeatherForecast?> GetByCity(string city)
    {
        return await context.WeatherForecasts.AsNoTracking().FirstOrDefaultAsync(forecast => forecast.City == city);
    }

    public async Task<WeatherForecast?> Add(WeatherForecast forecast)
    {
        if (await GetByCity(forecast.City) is not null)
            return null;

        context.WeatherForecasts.Add(forecast);
        try
        {
            await context.SaveChangesAsync();
            return forecast;
        }
        catch (DbUpdateException exception) when (exception.InnerException is MySqlException { Number: 1062 })
        {
            return null;
        }
    }
}
