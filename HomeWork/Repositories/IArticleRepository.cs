using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Repositories;

public interface IArticleRepository
{
    Task<List<Article>> FindAll(CancellationToken ct);
    Task<Article?> FindById(int id, CancellationToken ct);
    Task<Article> Add(Article article, CancellationToken ct);
    Task<Article> Update(Article article, CancellationToken ct);
    Task Delete(Article article, CancellationToken ct);
}
