namespace HomeWork.Models;

public record BDBook(
    int Id,
    string Title,
    string Author,
    int Year,
    decimal Price
);