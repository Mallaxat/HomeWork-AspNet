using HomeWork.DTO;
using HomeWork.Models;

namespace HomeWork.Repository;

public interface IBookRepository
{
    Task<List<BookDto>> GetAll();
    Task<BookDto?> GetById(int id);
    Task<Book> Add(BookCreateDto book);
    Task<bool> Delete(int id);
}
