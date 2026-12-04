using HomeWork.Task_2.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeWork.Task_2.Db;

public class WeatherDbContext(DbContextOptions<WeatherDbContext> options) : DbContext(options)
{
    public DbSet<WeatherForecast> WeatherForecasts => Set<WeatherForecast>();
    
}
