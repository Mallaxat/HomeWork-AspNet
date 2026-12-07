using HomeWork.Models;

namespace HomeWork.Repository;

public interface IServiceRepository
{
    Task<List<Book>> GetAllAsync(CancellationToken ct);

    Task<Book?> GetByIdAsync(int? id, CancellationToken ct);

    Task<Book> AddAsync(Book book, CancellationToken ct);

    Task<DTOBook> DeleteAsync(int? id, CancellationToken ct);

    Task<List<Book>> GetByGenreAsync(string genre, CancellationToken ct);
}
