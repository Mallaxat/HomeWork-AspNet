using HomeWork.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeWork.Repository;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().Property(book => book.Price).HasPrecision(18, 2);
    }
}
