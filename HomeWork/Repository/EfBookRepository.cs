using HomeWork.Db;
using HomeWork.DTO;
using HomeWork.Mapper;
using HomeWork.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeWork.Repository;

public class EfBookRepository(AppDbContext context):IBookRepository
{
    public async Task<List<BookDto>> GetAll()
    {
        var books= await context.Books.ToListAsync();
        return books.Select(x => x.ToBookDto()).ToList();
    }

    public async Task<BookDto?> GetById(int id)
    {
        //Важно, мы сначала получаем книгу, а потом эту книгу делаем моделью
        return (await context.Books.FindAsync(id))?.ToBookDto();
    }

    public async Task<Book> Add(BookCreateDto _book)
    {
        await BookSchema.EnsureCreatedAsync(context, nameof(AppDbContext.Books));
        var book = _book.ToBook();
        await context.Books.AddAsync(book);
        await context.SaveChangesAsync();
        return book;
    }

    public async Task<bool> Delete(int id)
    {
        if (!await BookSchema.TableExistsAsync(context, nameof(AppDbContext.Books)))
            return false;

        var book = await context.Books.FindAsync(id);
        if (book is null) return false;
        context.Books.Remove(book);
        await context.SaveChangesAsync();
        return true;
    }
}
