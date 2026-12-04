using HomeWork.DTO;
using HomeWork.Models;

namespace HomeWork.Mapper;

//Расширяем методы для Книги и для BookCreate
public static class BookMapper
{
    //Из Book в BookDto что отдаем клиенту
    //Расширяем модель, потому что из модели будет в новый объект оборачивать
    public static BookDto ToBookDto(this  Book book)
    {
        return new()
        {
            Id = book.Id,
            Name = book.Name,
            Autor = book.Autor,
            Count = book.Count
        };
    }
    //Из CreateDto в модель
    //То есть из того, что нам клиент прислал в модель
    public static Book ToBook(this BookCreateDto bookDto)
    {
        return new()
        {
            Id = bookDto.Id,
            Name = bookDto.Name,
            Autor = bookDto.Autor,
            Count = bookDto.Count
        };
    }
    
    
}