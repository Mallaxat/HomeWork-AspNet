using System.ComponentModel.DataAnnotations;

namespace asp_lesson_introduction.Dtos;

public record BookDto(
    [Required]
    [Range(1, int.MaxValue)]
    int Id,
    
    [Required]
    [MaxLength(64)]
    string Title,
    
    [Required]
    [MaxLength(128)]
    string Author
);