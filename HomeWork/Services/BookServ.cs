using HomeWork.Cache;
using HomeWork.DTO;
using HomeWork.Mapper;
using HomeWork.Repository;
using Microsoft.Extensions.Caching.Memory;

namespace HomeWork.Services;

public class BookServ(IBookRepository repository,MyMemoryCache  cache)
{
    private string keyValue = "servBook";
    
    public async Task<List<BookDto>> GetAll()
    {
        return await cache.GetOrCreateAsync(keyValue, async () =>
        {
            return await  repository.GetAll();
           
        });
      
    }

    public async Task<BookDto?> GetById(int id)
    {
        return await repository.GetById(id);
    }

    public async Task<BookDto> Add(BookCreateDto dto)
    {
        var book = await repository.Add(dto);
        await cache.InvalidateAsync(keyValue);
        return book.ToBookDto();
    }

    public async Task<bool> Delete(int id)
    {
        await cache.InvalidateAsync(keyValue);
        return await repository.Delete(id);
    }
    
}