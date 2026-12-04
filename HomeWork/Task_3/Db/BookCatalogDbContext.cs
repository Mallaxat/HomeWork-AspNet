using HomeWork.Task_3.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeWork.Task_3.Db;

public class BookCatalogDbContext(DbContextOptions<BookCatalogDbContext> options) : DbContext(options)
{
    public DbSet<CatalogBook> CatalogBooks => Set<CatalogBook>();
}
