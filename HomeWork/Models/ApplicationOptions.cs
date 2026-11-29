namespace HomeWork.Models;

public class ApplicationOptions
{
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public int MaxItems{ get; set; }
    public override string ToString()
    {
        return $"Name:{Name}, Version{Version}, MaxItems:{MaxItems}";
    }
}
