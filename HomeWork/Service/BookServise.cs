using HomeWork.Mapper;
using HomeWork.Models;
using HomeWork.Repository;
using Microsoft.AspNetCore.OutputCaching;

namespace HomeWork.Service;

public class BookServise(IServiceRepository repository,IOutputCacheStore cacheStore)
{
    public async Task<List<DTOBook>> GetAllAsync(CancellationToken ct)
    {
        var books = await repository.GetAllAsync(ct);

        return books.Select(b => b.ToDto()).ToList();
    }

    public async Task<DTOBook?> GetByIdAsync(int id, CancellationToken ct)
    {
        var book = await repository.GetByIdAsync(id, ct);

        return book?.ToDto();
    }

    public async Task<DTOBook> AddAsync(CreateDTObook dto, CancellationToken ct)
    {
        var book = dto.ToBook();

        var createdBook = await repository.AddAsync(book, ct);

        return createdBook.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        return await repository.DeleteAsync(id, ct);
    }

    public async Task<List<DTOBook>> GetByGenreAsync(
        string genre, CancellationToken ct)
    {
        var books = await repository.GetByGenreAsync(genre, ct);

        return books.Select(b => b.ToDto()).ToList();
    }
    
    public async Task<DTOBook> CreateBook(CreateDTObook createDtObook,CancellationToken ct)
    {
        var book = await repository.AddAsync(createDtObook.ToBook(), ct);
        await cacheStore.EvictByTagAsync(createDtObook.Genre, ct);
        return book.ToDto();
    }
    
}