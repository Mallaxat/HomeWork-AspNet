using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeWork.Task_2.Models;

public class WeatherForecast
{

    public string City { get; set; } = string.Empty;
    
    public DateTime Date { get; set; }
    public int TemperatureC { get; set; }
    
    public string Summary { get; set; } = string.Empty;
}
