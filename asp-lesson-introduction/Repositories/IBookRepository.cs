using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Repositories;

public interface IBookRepository
{
    Task<List<Book>> FindAll(CancellationToken ct);
    
    Task<Book?> FindById(int id, CancellationToken ct);
    
    Task<List<Book>> FindByAuthor(string author, CancellationToken ct);
    
    Task<Book> Insert(Book book, CancellationToken ct);
    
    Task<Book?> Update(Book book, CancellationToken ct);
    
    Task<bool> DeleteById(int id, CancellationToken ct);
}