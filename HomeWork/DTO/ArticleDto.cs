using System.ComponentModel.DataAnnotations;

namespace asp_lesson_introduction.DTO;

public class ArticleDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [Required]
    public string Content { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string Author { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
