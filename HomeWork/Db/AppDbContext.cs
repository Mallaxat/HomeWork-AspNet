using HomeWork.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeWork.Db;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books { get; set; }
}
