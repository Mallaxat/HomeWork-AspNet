using HomeWork.Models;

namespace HomeWork.Mapper;

public static class MapBook
{
    public static DTOBook ToDto(this Book book)
    {
        return new DTOBook(
            book.Id,
            book.Title,
            book.Author,
            book.Genre,
            book.Year,
            book.Price);
    }

    
    public static Book ToBook(this CreateDTObook dto)
    {
        return new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            Genre = dto.Genre,
            Year = dto.Year,
            Price = dto.Price
        };
        
    }
}