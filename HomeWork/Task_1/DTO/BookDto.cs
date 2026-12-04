namespace HomeWork.DTO;

//Что ОТДАЕМ пользователю
public class BookDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int Count { get; set; }
}