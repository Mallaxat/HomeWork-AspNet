using asp_lesson_introduction.Models;
using Microsoft.EntityFrameworkCore;

namespace asp_lesson_introduction.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(article => article.Id);

            entity.Property(article => article.Title)
                .IsRequired()
                .HasMaxLength(Article.TitleMaxLength);

            entity.Property(article => article.Content).IsRequired();

            entity.Property(article => article.Author)
                .IsRequired()
                .HasMaxLength(Article.AuthorMaxLength);

            entity.Property(article => article.CreatedAt).IsRequired();
            entity.Property(article => article.UpdatedAt).IsRequired(false);

            // SQLite не ограничивает длину TEXT через HasMaxLength.
            entity.ToTable("Articles", table =>
            {
                table.HasCheckConstraint("CK_Articles_Title_Length",
                    $"length(Title) <= {Article.TitleMaxLength}");
                table.HasCheckConstraint("CK_Articles_Author_Length",
                    $"length(Author) <= {Article.AuthorMaxLength}");
            });
        });
    }
}
