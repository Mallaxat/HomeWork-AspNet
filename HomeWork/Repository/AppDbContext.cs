using HomeWork.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeWork.Repository;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
}
