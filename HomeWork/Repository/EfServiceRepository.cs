using HomeWork.Mapper;
using HomeWork.Models;

namespace HomeWork.Repository;
using Microsoft.EntityFrameworkCore;


public class EfServiceRepository(AppDbContext context) : IServiceRepository
{
    public async Task<List<BDBook>> GetAllAsync()
    {
        return await context.Books
            .AsNoTracking()
            .Select(b => new BDBook(
                b.Id,
                b.Title,
                b.Author,
                b.Year,
                b.Price))
            .ToListAsync();
    }

    public async Task<BDBook?> GetByIdAsync(int id)
    {
        return await context.Books
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BDBook(
                b.Id,
                b.Title,
                b.Author,
                b.Year,
                b.Price))
            .FirstOrDefaultAsync();
    }
    public async Task<BDBook> AddAsync(CreateBDbook dto)
    {
        var book = dto.ToCreateBDbook();

        context.Books.Add(book);
        await context.SaveChangesAsync();

        return book.ToDto();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await context.Books.FindAsync(id);

        if (book is null) return false;

        context.Books.Remove(book);
        await context.SaveChangesAsync();

        return true;
    }
}