using Microsoft.EntityFrameworkCore;

namespace HomeWork.Task_2;

public class BookDb(DbContextOptions<BookDb> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();


}
