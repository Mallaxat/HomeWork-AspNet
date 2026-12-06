using HomeWork.Mapper;
using HomeWork.Models;

namespace HomeWork.Repository;
using Microsoft.EntityFrameworkCore;


public class EfServiceRepository(AppDbContext context) : IServiceRepository
{
    public async Task<List<Book>> GetAllAsync(CancellationToken ct)
    {
        return await context.Books
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<Book?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await context.Books
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id, ct);
    }

    public async Task<Book> AddAsync(Book book, CancellationToken ct)
    {
        context.Books.Add(book);

        await context.SaveChangesAsync(ct);

        return book;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var book = await context.Books.FindAsync([id], ct);

        if (book is null)
            return false;

        context.Books.Remove(book);

        await context.SaveChangesAsync(ct);

        return true;
    }

    public async Task<List<Book>> GetByGenreAsync(
        string genre, CancellationToken ct)
    {
        return await context.Books
            .AsNoTracking()
            .Where(b => b.Genre == genre)
            .ToListAsync(ct);
    }
}