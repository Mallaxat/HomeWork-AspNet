using asp_lesson_introduction.Models;
using Microsoft.EntityFrameworkCore;

namespace asp_lesson_introduction.Db;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Book> Books { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                Id = 1,
                Title = "The Dark Knight",
                Author = "J.R.R. Tolkien",
            },
            new Book
            {
                Id = 2,
                Title = "Clean Code",
                Author = "Robert Martin",
            },
            new Book
            {
                Id = 3,
                Title = "Clean Architecture",
                Author = "Robert Martin",
            }
        );
        
        modelBuilder
            .Entity<User>()
            .Property(e => e.Role)
            .HasConversion<string>();
    }
}