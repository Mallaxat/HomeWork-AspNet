using System.ComponentModel.DataAnnotations;

namespace asp_lesson_introduction.Models;

public class Book
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(64)]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(128)]
    public string Author { get; set; } = string.Empty;
}