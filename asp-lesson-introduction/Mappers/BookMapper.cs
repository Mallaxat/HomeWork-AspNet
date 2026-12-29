using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Mappers;

public static class BookMapper
{
    public static BookDto ToDto(this Book book) => new(book.Id, book.Title, book.Author);
    
    public static List<BookDto> ToDto(this List<Book> books) => [.. books.Select(ToDto)];
    
    public static Book ToModel(this BookDto dto) => new()
    {
        Id = dto.Id,
        Title = dto.Title,
        Author = dto.Author
    };

    public static Book ToModel(this BookCreateDto dto) => new()
    {
        Title = dto.Title,
        Author = dto.Author
    };
}