using HomeWork.Models;

namespace HomeWork.Mapper;

public static class MapBook
{
    public static BDBook ToDto(this Book book)
    {
        return new BDBook(
            book.Id,
            book.Title,
            book.Author,
            book.Year,
            book.Price);
    }

    
    public static Book ToCreateBDbook(this CreateBDbook dto)
    {
        return new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            Year = dto.Year,
            Price = dto.Price
        };
        
    }
}