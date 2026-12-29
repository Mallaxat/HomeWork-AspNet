namespace asp_lesson_introduction.Models;

public class Article
{
    public const int TitleMaxLength = 200;
    public const int AuthorMaxLength = 100;

    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
