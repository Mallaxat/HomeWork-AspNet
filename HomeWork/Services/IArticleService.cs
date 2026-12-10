using asp_lesson_introduction.DTO;

namespace asp_lesson_introduction.Services;

public interface IArticleService
{
    Task<List<ArticleDto>> ListArticles(CancellationToken ct);
    Task<ArticleDto> GetArticleById(int id, CancellationToken ct);
    Task<ArticleDto> CreateArticle(CreateArticleDto dto, CancellationToken ct);
    Task<ArticleDto> UpdateArticle(int id, UpdateArticleDto dto, CancellationToken ct);
    Task DeleteArticle(int id, CancellationToken ct);
}
