using System.ComponentModel.DataAnnotations;

namespace asp_lesson_introduction.Dtos;

public record BookCreateDto(
    [Required]
    [MaxLength(64)]
    string Title,
    
    [Required]
    [MaxLength(128)]
    string Author
);