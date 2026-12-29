using asp_lesson_introduction.Dtos;

namespace asp_lesson_introduction.Services;

public interface IBookService
{
    Task<List<BookDto>> ListBooks(CancellationToken ct);
    
    Task<BookDto> GetBookById(int id, CancellationToken ct);

    Task<List<BookDto>> ListAuthorBooks(string author, CancellationToken ct);
    
    Task<BookDto> CreateBook(BookCreateDto dto, CancellationToken ct);
    
    Task<BookDto> UpdateBook(BookDto dto, CancellationToken ct);
    
    Task<bool> DeleteBook(int id, CancellationToken ct);
}