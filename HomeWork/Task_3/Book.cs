namespace HomeWork.Task_3;

public class Book
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int Count { get; set; }
}

public record BookInput(string Name, string Autor, int Count);
