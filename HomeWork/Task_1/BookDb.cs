using Microsoft.EntityFrameworkCore;

namespace HomeWork.Task_1;

public class BookDb(DbContextOptions<BookDb> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Начальные книги позволяют проверить чтение сразу после запуска.
        modelBuilder.Entity<Book>().HasData(new Book { Id = 1, Name = "Дубровский", Autor = "Пушкин", Count = 5 });
    }
}
