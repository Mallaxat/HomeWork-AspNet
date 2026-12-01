using HomeWork.Db;
using HomeWork.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeWork.Repository;

public class EfBookRepository(AppDbContext context):IBookRepository
{
    public async Task<List<Book>> GetAll()
    {
        return await context.Books.ToListAsync();
    }

    public async Task<Book?> GetById(int id)
    {
        return await context.Books.FindAsync(id);
    }

    public async Task<Book> Add(Book book)
    {
        await context.Books.AddAsync(book);
        await context.SaveChangesAsync();
        return book;
    }

    public async Task<bool> Delete(int id)
    {
        var book = await context.Books.FindAsync(id);
        if (book is null) return false;
        context.Books.Remove(book);
        await context.SaveChangesAsync();
        return true;
    }
}