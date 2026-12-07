using HomeWork.Mapper;
using HomeWork.Models;
using HomeWork.Repository;
using Microsoft.AspNetCore.OutputCaching;
using MySqlX.XDevAPI.Common;

namespace HomeWork.Service;

public class BookServise(IServiceRepository repository,IOutputCacheStore store,ILogger<BookServise> loger)
{
    public async Task<List<DTOBook>> GetAllAsync(CancellationToken ct)
    {
        var books = await repository.GetAllAsync(ct);

        return books.Select(b => b.ToDto()).ToList();
    }

    public async Task<DTOBook?> GetByIdAsync(int? id, CancellationToken ct)
    {
        if (id is null) return null;
        var book = await repository.GetByIdAsync(id, ct);

        return book?.ToDto();
    }

    public async Task<DTOBook> AddAsync(CreateDTObook dto, CancellationToken ct)
    {
        loger.LogInformation("AddAsync complete and cache clear");
        var book = dto.ToBook();
        var createdBook = await repository.AddAsync(book, ct);
        string tagCache = $"{book.Genre}Cache";
        await store.EvictByTagAsync(tagCache,ct);
        return createdBook.ToDto();
    }

    public async Task<DTOBook> DeleteAsync(int? id, CancellationToken ct)
    {
        if (id is null) return null;
        var result=await repository.DeleteAsync(id, ct);
        await store.EvictByTagAsync(result.Genre,ct);
        return result;
    }

    public async Task<List<DTOBook>> GetByGenreAsync(
        string genre, CancellationToken ct)
    {
        var books = await repository.GetByGenreAsync(genre, ct);
        return books.Select(b => b.ToDto()).ToList();
    }
    
    public async Task<DTOBook> CreateBook(CreateDTObook createDtObook,CancellationToken ct,IOutputCacheStore store)
    {
        var book = await repository.AddAsync(createDtObook.ToBook(), ct);
        await store.EvictByTagAsync(createDtObook.Genre, ct);
        await store.EvictByTagAsync(book.Genre, ct);
        return book.ToDto();
    }
    
}