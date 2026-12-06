namespace HomeWork.Models;

public record CreateBDbook(
    string Title,
    string Author,
    int Year,
    decimal Price
);