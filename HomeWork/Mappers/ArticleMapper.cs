using asp_lesson_introduction.DTO;
using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Mappers;

public static class ArticleMapper
{
    // Article -> ArticleDto
    public static ArticleDto ToArticleDto(this Article article)
    {
        return new ArticleDto
        {
            Id = article.Id,
            Title = article.Title,
            Content = article.Content,
            Author = article.Author,
            CreatedAt = article.CreatedAt,
            UpdatedAt = article.UpdatedAt
        };
    }

    // CreateArticleDto -> Article
    public static Article ToArticle(this CreateArticleDto dto)
    {
        return new Article
        {
            Title = dto.Title,
            Content = dto.Content,
            Author = dto.Author
        };
    }

    // UpdateArticleDto -> существующая Article
    public static void UpdateArticle(this Article article, UpdateArticleDto dto)
    {
        article.Title = dto.Title;
        article.Content = dto.Content;
        article.Author = dto.Author;
    }
}
