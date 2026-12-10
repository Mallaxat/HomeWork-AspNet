using asp_lesson_introduction.DTO;
using asp_lesson_introduction.Mappers;
using asp_lesson_introduction.Models;
using asp_lesson_introduction.Repositories;

namespace asp_lesson_introduction.Services;

public class ArticleService(IArticleRepository repository) : IArticleService
{
    public async Task<List<ArticleDto>> ListArticles(CancellationToken ct)
    {
        var articles = await repository.FindAll(ct);
        return articles.Select(article => article.ToArticleDto()).ToList();
    }

    public async Task<ArticleDto> GetArticleById(int id, CancellationToken ct)
    {
        var article = await repository.FindById(id, ct);

        if (article is null)
        {
            throw new KeyNotFoundException($"Статья с ID {id} не найдена");
        }

        return article.ToArticleDto();
    }

    public async Task<ArticleDto> CreateArticle(CreateArticleDto dto, CancellationToken ct)
    {
        ValidateArticle(dto.Title, dto.Content, dto.Author);

        var article = dto.ToArticle();
        article.CreatedAt = DateTime.UtcNow;

        await repository.Add(article, ct);
        return article.ToArticleDto();
    }

    public async Task<ArticleDto> UpdateArticle(int id, UpdateArticleDto dto, CancellationToken ct)
    {
        var article = await repository.FindById(id, ct);

        if (article is null)
        {
            throw new KeyNotFoundException($"Статья с ID {id} не найдена");
        }

        ValidateArticle(dto.Title, dto.Content, dto.Author);

        article.UpdateArticle(dto);
        article.UpdatedAt = DateTime.UtcNow;

        await repository.Update(article, ct);
        return article.ToArticleDto();
    }

    public async Task DeleteArticle(int id, CancellationToken ct)
    {
        var article = await repository.FindById(id, ct);

        if (article is null)
        {
            throw new KeyNotFoundException($"Статья с ID {id} не найдена");
        }

        await repository.Delete(article, ct);
    }

    private static void ValidateArticle(string title, string content, string author)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Заголовок не должен быть пустым");
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Текст статьи не должен быть пустым");
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("Имя автора не должно быть пустым");
        }

        if (title.Length > Article.TitleMaxLength)
        {
            throw new ArgumentException($"Заголовок не должен превышать {Article.TitleMaxLength} символов");
        }

        if (author.Length > Article.AuthorMaxLength)
        {
            throw new ArgumentException($"Имя автора не должно превышать {Article.AuthorMaxLength} символов");
        }
    }
}
