namespace HomeWork.Models;

public record DTOBook(
    int Id,
    string Title,
    string Author,
    string Genre,
    int Year,
    decimal Price
);