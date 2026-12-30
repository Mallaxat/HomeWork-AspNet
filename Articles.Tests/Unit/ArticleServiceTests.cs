using asp_lesson_introduction;
using asp_lesson_introduction.DTO;
using asp_lesson_introduction.Models;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Articles.Tests.Unit;

public sealed class ArticleServiceTests : IDisposable
{
    private static readonly CancellationToken Ct = CancellationToken.None;
    private readonly Mock<IArticleRepository> _repository = new(MockBehavior.Strict);
    private readonly Mock<IOutputCacheStore> _outputCacheStore = new();
    private readonly ServiceProvider _serviceProvider;
    private readonly IArticleService _service;

    public ArticleServiceTests()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddHybridCache();
        _serviceProvider = services.BuildServiceProvider();

        _service = new ArticleService(
            _repository.Object,
            _serviceProvider.GetRequiredService<HybridCache>(),
            NullLogger<ArticleService>.Instance,
            _outputCacheStore.Object);
    }

    [Fact]
    public async Task ListArticles_ReturnsDtoListAndCachesIt()
    {
        // Arrange
        List<Article> articles =
        [
            new() { Id = 1, Title = "Первая", Content = "Текст 1", Author = "Автор 1" },
            new() { Id = 2, Title = "Вторая", Content = "Текст 2", Author = "Автор 2" }
        ];
        _repository.Setup(repository => repository.FindAll(Ct)).ReturnsAsync(articles);

        // Act
        var firstResult = await _service.ListArticles(Ct);
        var secondResult = await _service.ListArticles(Ct);

        // Assert
        Assert.Equal(2, firstResult.Count);
        Assert.Equal(1, firstResult[0].Id);
        Assert.Equal("Первая", firstResult[0].Title);
        Assert.Equal("Текст 1", firstResult[0].Content);
        Assert.Equal("Автор 1", firstResult[0].Author);
        Assert.Equal("Вторая", firstResult[1].Title);
        Assert.Equal(firstResult[0].Title, secondResult[0].Title);
        _repository.Verify(repository => repository.FindAll(Ct), Times.Once);
    }

    [Fact]
    public async Task ListArticles_EmptyRepositoryReturnsEmptyList()
    {
        // Arrange
        _repository.Setup(repository => repository.FindAll(Ct)).ReturnsAsync([]);

        // Act
        var result = await _service.ListArticles(Ct);

        // Assert
        Assert.Empty(result);
        _repository.Verify(repository => repository.FindAll(Ct), Times.Once);
    }

    [Fact]
    public async Task GetArticleById_ReturnsDtoAndCachesIt()
    {
        // Arrange
        var article = new Article { Id = 5, Title = "Статья", Content = "Содержимое", Author = "Автор" };
        _repository.Setup(repository => repository.FindById(5, Ct)).ReturnsAsync(article);

        // Act
        var firstResult = await _service.GetArticleById(5, Ct);
        var secondResult = await _service.GetArticleById(5, Ct);

        // Assert
        Assert.Equal(5, firstResult.Id);
        Assert.Equal("Статья", firstResult.Title);
        Assert.Equal("Содержимое", firstResult.Content);
        Assert.Equal("Автор", firstResult.Author);
        Assert.Equal(firstResult.Title, secondResult.Title);
        _repository.Verify(repository => repository.FindById(5, Ct), Times.Once);
    }

    [Fact]
    public async Task GetArticleById_MissingArticleThrows()
    {
        // Arrange
        _repository.Setup(repository => repository.FindById(999, Ct)).ReturnsAsync((Article?)null);

        // Act / Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetArticleById(999, Ct));
        _repository.Verify(repository => repository.FindById(999, Ct), Times.Once);
    }

    [Fact]
    public async Task CreateArticle_SavesFieldsAndCreatedAt()
    {
        // Arrange
        var dto = new CreateArticleDto { Title = "Новая", Content = "Новый текст", Author = "Автор" };
        Article? insertedArticle = null;
        _repository.Setup(repository => repository.Add(It.Is<Article>(article =>
                article.Title == dto.Title && article.Content == dto.Content &&
                article.Author == dto.Author && article.CreatedAt != default && article.UpdatedAt == null), Ct))
            .Callback<Article, CancellationToken>((article, _) =>
            {
                insertedArticle = article;
                article.Id = 10;
            })
            .ReturnsAsync(() => insertedArticle!);

        var before = DateTime.UtcNow;

        // Act
        var result = await _service.CreateArticle(dto, Ct);
        var after = DateTime.UtcNow;

        // Assert
        Assert.NotNull(insertedArticle);
        Assert.Equal(10, result.Id);
        Assert.Equal(dto.Title, result.Title);
        Assert.Equal(dto.Content, result.Content);
        Assert.Equal(dto.Author, result.Author);
        Assert.InRange(result.CreatedAt, before, after);
        Assert.Null(result.UpdatedAt);
        _repository.Verify(repository => repository.Add(It.IsAny<Article>(), Ct), Times.Once);
        _outputCacheStore.Verify(store => store.EvictByTagAsync(Keys.ArticleTag, Ct), Times.Once);
    }

    [Fact]
    public async Task CreateArticle_InvalidatesCachedList()
    {
        // Arrange
        var existing = new Article { Id = 1, Title = "Старая", Content = "Текст", Author = "Автор" };
        var added = new Article { Id = 2, Title = "Новая", Content = "Новый текст", Author = "Автор" };
        _repository.SetupSequence(repository => repository.FindAll(Ct))
            .ReturnsAsync([existing])
            .ReturnsAsync([existing, added]);
        _repository.Setup(repository => repository.Add(It.IsAny<Article>(), Ct)).ReturnsAsync(added);

        // Act
        var before = await _service.ListArticles(Ct);
        await _service.CreateArticle(new CreateArticleDto
        {
            Title = "Новая", Content = "Новый текст", Author = "Автор"
        }, Ct);
        var after = await _service.ListArticles(Ct);

        // Assert
        Assert.Single(before);
        Assert.Equal(2, after.Count);
        _repository.Verify(repository => repository.FindAll(Ct), Times.Exactly(2));
        _outputCacheStore.Verify(store => store.EvictByTagAsync(Keys.ArticleTag, Ct), Times.Once);
    }

    [Fact]
    public async Task UpdateArticle_ChangesFieldsButPreservesIdAndCreationDate()
    {
        // Arrange
        var createdAt = new DateTime(2025, 1, 10, 12, 0, 0, DateTimeKind.Utc);
        var article = new Article
        {
            Id = 7, Title = "Старое название", Content = "Старый текст", Author = "Старый автор",
            CreatedAt = createdAt
        };
        var dto = new UpdateArticleDto
        {
            Title = "Новое название", Content = "Новый текст", Author = "Новый автор"
        };
        _repository.Setup(repository => repository.FindById(7, Ct)).ReturnsAsync(article);
        _repository.Setup(repository => repository.Update(It.Is<Article>(a =>
                a.Id == 7 && a.CreatedAt == createdAt && a.Title == dto.Title &&
                a.Content == dto.Content && a.Author == dto.Author && a.UpdatedAt != null), Ct))
            .ReturnsAsync(article);
        var before = DateTime.UtcNow;

        // Act
        var result = await _service.UpdateArticle(7, dto, Ct);
        var after = DateTime.UtcNow;

        // Assert
        Assert.Equal(7, result.Id);
        Assert.Equal(createdAt, result.CreatedAt);
        Assert.Equal(dto.Title, result.Title);
        Assert.Equal(dto.Content, result.Content);
        Assert.Equal(dto.Author, result.Author);
        Assert.NotNull(result.UpdatedAt);
        Assert.InRange(result.UpdatedAt.Value, before, after);
        _repository.Verify(repository => repository.Update(It.IsAny<Article>(), Ct), Times.Once);
        _outputCacheStore.Verify(store => store.EvictByTagAsync(Keys.ArticleTag, Ct), Times.Once);
    }

    [Fact]
    public async Task UpdateArticle_InvalidatesCachedArticle()
    {
        // Arrange
        var article = new Article { Id = 3, Title = "До", Content = "Текст", Author = "Автор" };
        _repository.Setup(repository => repository.FindById(3, Ct)).ReturnsAsync(article);
        _repository.Setup(repository => repository.Update(It.IsAny<Article>(), Ct)).ReturnsAsync(article);

        // Act
        var before = await _service.GetArticleById(3, Ct);
        await _service.UpdateArticle(3, new UpdateArticleDto
        {
            Title = "После", Content = "Текст", Author = "Автор"
        }, Ct);
        var after = await _service.GetArticleById(3, Ct);

        // Assert
        Assert.Equal("До", before.Title);
        Assert.Equal("После", after.Title);
        _repository.Verify(repository => repository.FindById(3, Ct), Times.Exactly(3));
        _outputCacheStore.Verify(store => store.EvictByTagAsync(Keys.ArticleTag, Ct), Times.Once);
    }

    [Fact]
    public async Task UpdateArticle_MissingArticleThrowsAndDoesNotSave()
    {
        // Arrange
        _repository.Setup(repository => repository.FindById(999, Ct)).ReturnsAsync((Article?)null);
        var dto = new UpdateArticleDto { Title = "Тест", Content = "Текст", Author = "Автор" };

        // Act / Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateArticle(999, dto, Ct));
        _repository.Verify(repository => repository.Update(It.IsAny<Article>(), Ct), Times.Never);
        _outputCacheStore.Verify(store => store.EvictByTagAsync(It.IsAny<string>(), Ct), Times.Never);
    }

    [Fact]
    public async Task DeleteArticle_RemovesExistingArticle()
    {
        // Arrange
        var article = new Article { Id = 8, Title = "Статья", Content = "Текст", Author = "Автор" };
        _repository.Setup(repository => repository.FindById(8, Ct)).ReturnsAsync(article);
        _repository.Setup(repository => repository.Delete(It.Is<Article>(a => a.Id == 8), Ct))
            .Returns(Task.CompletedTask);

        // Act
        await _service.DeleteArticle(8, Ct);

        // Assert
        _repository.Verify(repository => repository.Delete(It.Is<Article>(a => a.Id == 8), Ct), Times.Once);
        _outputCacheStore.Verify(store => store.EvictByTagAsync(Keys.ArticleTag, Ct), Times.Once);
    }

    [Fact]
    public async Task DeleteArticle_InvalidatesCachedArticleAndList()
    {
        // Arrange
        var article = new Article { Id = 4, Title = "Статья", Content = "Текст", Author = "Автор" };
        _repository.SetupSequence(repository => repository.FindAll(Ct))
            .ReturnsAsync([article])
            .ReturnsAsync([]);
        _repository.SetupSequence(repository => repository.FindById(4, Ct))
            .ReturnsAsync(article)
            .ReturnsAsync(article)
            .ReturnsAsync((Article?)null);
        _repository.Setup(repository => repository.Delete(article, Ct)).Returns(Task.CompletedTask);

        // Act
        Assert.Single(await _service.ListArticles(Ct));
        Assert.Equal(4, (await _service.GetArticleById(4, Ct)).Id);
        await _service.DeleteArticle(4, Ct);
        var listAfter = await _service.ListArticles(Ct);

        // Assert
        Assert.Empty(listAfter);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetArticleById(4, Ct));
        _repository.Verify(repository => repository.FindAll(Ct), Times.Exactly(2));
        _repository.Verify(repository => repository.FindById(4, Ct), Times.Exactly(3));
        _outputCacheStore.Verify(store => store.EvictByTagAsync(Keys.ArticleTag, Ct), Times.Once);
    }

    [Fact]
    public async Task DeleteArticle_MissingArticleThrowsAndDoesNotDelete()
    {
        // Arrange
        _repository.Setup(repository => repository.FindById(999, Ct)).ReturnsAsync((Article?)null);

        // Act / Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteArticle(999, Ct));
        _repository.Verify(repository => repository.Delete(It.IsAny<Article>(), Ct), Times.Never);
        _outputCacheStore.Verify(store => store.EvictByTagAsync(It.IsAny<string>(), Ct), Times.Never);
    }

    [Theory]
    [InlineData("", "Текст", "Автор")]
    [InlineData("Название", "", "Автор")]
    [InlineData("Название", "Текст", "")]
    [InlineData(" ", "Текст", "Автор")]
    public async Task CreateArticle_InvalidFieldsDoNotSave(string title, string content, string author)
    {
        // Arrange
        var dto = new CreateArticleDto { Title = title, Content = content, Author = author };

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateArticle(dto, Ct));
        _repository.Verify(repository => repository.Add(It.IsAny<Article>(), Ct), Times.Never);
    }

    [Fact]
    public async Task CreateArticle_TooLongTitleDoesNotSave()
    {
        // Arrange
        var dto = new CreateArticleDto
        {
            Title = new string('A', Article.TitleMaxLength + 1), Content = "Текст", Author = "Автор"
        };

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateArticle(dto, Ct));
        _repository.Verify(repository => repository.Add(It.IsAny<Article>(), Ct), Times.Never);
    }

    [Fact]
    public async Task CreateArticle_TooLongAuthorDoesNotSave()
    {
        // Arrange
        var dto = new CreateArticleDto
        {
            Title = "Название", Content = "Текст", Author = new string('A', Article.AuthorMaxLength + 1)
        };

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateArticle(dto, Ct));
        _repository.Verify(repository => repository.Add(It.IsAny<Article>(), Ct), Times.Never);
    }

    [Theory]
    [InlineData("", "Текст", "Автор")]
    [InlineData("Название", "", "Автор")]
    [InlineData("Название", "Текст", "")]
    public async Task UpdateArticle_InvalidFieldsDoNotSave(string title, string content, string author)
    {
        // Arrange
        var article = new Article { Id = 9, Title = "Исходная", Content = "Текст", Author = "Автор" };
        _repository.Setup(repository => repository.FindById(9, Ct)).ReturnsAsync(article);
        var dto = new UpdateArticleDto { Title = title, Content = content, Author = author };

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateArticle(9, dto, Ct));
        Assert.Equal("Исходная", article.Title);
        _repository.Verify(repository => repository.Update(It.IsAny<Article>(), Ct), Times.Never);
    }

    [Fact]
    public async Task UpdateArticle_TooLongAuthorDoesNotSave()
    {
        // Arrange
        var article = new Article { Id = 9, Title = "Исходная", Content = "Текст", Author = "Автор" };
        _repository.Setup(repository => repository.FindById(9, Ct)).ReturnsAsync(article);
        var dto = new UpdateArticleDto
        {
            Title = "Название", Content = "Текст", Author = new string('A', Article.AuthorMaxLength + 1)
        };

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateArticle(9, dto, Ct));
        _repository.Verify(repository => repository.Update(It.IsAny<Article>(), Ct), Times.Never);
    }

    [Fact]
    public async Task UpdateArticle_TooLongTitleDoesNotSave()
    {
        // Arrange
        var article = new Article { Id = 9, Title = "Исходная", Content = "Текст", Author = "Автор" };
        _repository.Setup(repository => repository.FindById(9, Ct)).ReturnsAsync(article);
        var dto = new UpdateArticleDto
        {
            Title = new string('A', Article.TitleMaxLength + 1), Content = "Текст", Author = "Автор"
        };

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateArticle(9, dto, Ct));
        _repository.Verify(repository => repository.Update(It.IsAny<Article>(), Ct), Times.Never);
    }

    public void Dispose() => _serviceProvider.Dispose();
}
