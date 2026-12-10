using asp_lesson_introduction.Data;
using asp_lesson_introduction.Models;
using Microsoft.EntityFrameworkCore;

namespace asp_lesson_introduction.Repositories;

public class ArticleRepository(AppDbContext context) : IArticleRepository
{
    public async Task<List<Article>> FindAll(CancellationToken ct)
    {
        return await context.Articles.AsNoTracking().ToListAsync(ct);
    }

    public async Task<Article?> FindById(int id, CancellationToken ct)
    {
        return await context.Articles.FirstOrDefaultAsync(article => article.Id == id, ct);
    }

    public async Task<Article> Add(Article article, CancellationToken ct)
    {
        await context.Articles.AddAsync(article, ct);
        await context.SaveChangesAsync(ct);
        return article;
    }

    public async Task<Article> Update(Article article, CancellationToken ct)
    {
        context.Articles.Update(article);
        context.Entry(article).Property(a => a.CreatedAt).IsModified = false;
        await context.SaveChangesAsync(ct);
        return article;
    }

    public async Task Delete(Article article, CancellationToken ct)
    {
        context.Articles.Remove(article);
        await context.SaveChangesAsync(ct);
    }
}
