namespace HomeWork.DTO;

//Что ПОЛУЧАЕМ от пользователя
public class BookCreateDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int Count { get; set; }
}