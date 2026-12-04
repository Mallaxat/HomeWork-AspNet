using HomeWork.Repository;
using HomeWork.Task_3.Db;
using HomeWork.Task_3.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeWork.Task_3.Repository;

public class EfBookCatalogRepository(BookCatalogDbContext context) : IBookCatalogRepository
{
    private const string TableName = nameof(BookCatalogDbContext.CatalogBooks);

    public async Task<List<CatalogBook>> GetAll()
    {
        if (!await BookSchema.TableExistsAsync(context, TableName))
            return [];

        return await context.CatalogBooks.AsNoTracking().ToListAsync();
    }

    public async Task<CatalogBook?> GetById(int id)
    {
        if (!await BookSchema.TableExistsAsync(context, TableName))
            return null;

        return await context.CatalogBooks.FindAsync(id);
    }

    public async Task<CatalogBook> Add(CatalogBookInput input)
    {
        await BookSchema.EnsureCreatedAsync(context, TableName);
        var book = new CatalogBook { Name = input.Name, Autor = input.Autor, Count = input.Count };
        context.CatalogBooks.Add(book);
        await context.SaveChangesAsync();
        return book;
    }

    public async Task<CatalogBook?> Update(int id, CatalogBookInput input)
    {
        var book = await GetById(id);
        if (book is null) return null;

        book.Name = input.Name;
        book.Autor = input.Autor;
        book.Count = input.Count;
        await context.SaveChangesAsync();
        return book;
    }

    public async Task<bool> Delete(int id)
    {
        var book = await GetById(id);
        if (book is null) return false;

        context.CatalogBooks.Remove(book);
        await context.SaveChangesAsync();
        return true;
    }
}
