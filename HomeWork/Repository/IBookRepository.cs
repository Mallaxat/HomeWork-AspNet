using HomeWork.Models;

namespace HomeWork.Repository;

public interface IBookRepository
{
    Task<List<Book>> GetAll();
    Task<Book?> GetById(int id);
    Task<Book> Add(Book book);
    Task<bool> Delete(int id);
}