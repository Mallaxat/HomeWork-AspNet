using asp_lesson_introduction;
using asp_lesson_introduction.Data;
using asp_lesson_introduction.DTO;
using asp_lesson_introduction.Models;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Articles.IntegrationTests;

public class ArticleServiceIntegrationTests : IDisposable
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    private readonly ServiceProvider _serviceProvider;

    public ArticleServiceIntegrationTests()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        var databaseName = Guid.NewGuid().ToString();
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase(databaseName));
        services.AddHybridCache();
        services.AddOutputCache();
        services.AddScoped<IArticleRepository, ArticleRepository>();
        services.AddScoped<IArticleService, ArticleService>();

        _serviceProvider = services.BuildServiceProvider();
    }

    [Fact]
    public async Task ListArticles_ReturnsArticlesFromDatabase()
    {
        // Arrange
        await SeedArticles();

        // Act
        using var scope = _serviceProvider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
        var result = await service.ListArticles(Ct);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, article => article.Title == "Первая статья");
        Assert.Contains(result, article => article.Title == "Вторая статья");
    }

    [Fact]
    public async Task ListArticles_EmptyDatabase_ReturnsEmptyList()
    {
        // Act
        using var scope = _serviceProvider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
        var result = await service.ListArticles(Ct);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetArticleById_ExistingArticle_ReturnsArticle()
    {
        // Arrange
        var id = await SeedArticles();

        // Act
        using var scope = _serviceProvider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
        var result = await service.GetArticleById(id, Ct);

        // Assert
        Assert.Equal(id, result.Id);
        Assert.Equal("Первая статья", result.Title);
        Assert.Equal("Автор 1", result.Author);
    }

    [Fact]
    public async Task GetArticleById_UnknownId_Throws()
    {
        // Act + Assert
        using var scope = _serviceProvider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.GetArticleById(999, Ct));
    }

    [Fact]
    public async Task CreateArticle_SavesArticleInDatabase()
    {
        // Arrange
        var dto = new CreateArticleDto
        {
            Title = "Новая статья", Content = "Новый текст", Author = "Новый автор"
        };
        var before = DateTime.UtcNow;

        // Act
        ArticleDto result;
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            result = await service.CreateArticle(dto, Ct);
        }

        // Assert: проверяем через новый контекст, а не через кэш
        using var checkScope = _serviceProvider.CreateScope();
        var db = checkScope.ServiceProvider.GetRequiredService<AppDbContext>();
        var saved = await db.Articles.AsNoTracking().SingleAsync();
        Assert.Equal(result.Id, saved.Id);
        Assert.Equal(dto.Title, saved.Title);
        Assert.Equal(dto.Content, saved.Content);
        Assert.Equal(dto.Author, saved.Author);
        Assert.InRange(saved.CreatedAt, before, DateTime.UtcNow);
        Assert.Null(saved.UpdatedAt);
    }

    [Fact]
    public async Task UpdateArticle_ChangesFieldsButKeepsIdAndCreationDate()
    {
        // Arrange
        var id = await SeedArticles();
        DateTime createdAt;
        using (var scope = _serviceProvider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            createdAt = (await db.Articles.AsNoTracking().SingleAsync(a => a.Id == id)).CreatedAt;
        }
        var dto = new UpdateArticleDto
        {
            Title = "Новый заголовок", Content = "Изменённый текст", Author = "Другой автор"
        };
        var before = DateTime.UtcNow;

        // Act
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            await service.UpdateArticle(id, dto, Ct);
        }

        // Assert
        using var checkScope = _serviceProvider.CreateScope();
        var dbCheck = checkScope.ServiceProvider.GetRequiredService<AppDbContext>();
        var saved = await dbCheck.Articles.AsNoTracking().SingleAsync(a => a.Id == id);
        Assert.Equal(id, saved.Id);
        Assert.Equal(dto.Title, saved.Title);
        Assert.Equal(dto.Content, saved.Content);
        Assert.Equal(dto.Author, saved.Author);
        Assert.Equal(createdAt, saved.CreatedAt);
        Assert.NotNull(saved.UpdatedAt);
        Assert.InRange(saved.UpdatedAt.Value, before, DateTime.UtcNow);
    }

    [Fact]
    public async Task UpdateArticle_UnknownId_DoesNotChangeDatabase()
    {
        // Arrange
        await SeedArticles();
        var dto = new UpdateArticleDto
        {
            Title = "Изменённая", Content = "Текст", Author = "Автор"
        };

        // Act + Assert
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => service.UpdateArticle(999, dto, Ct));
        }
        using var checkScope = _serviceProvider.CreateScope();
        var db = checkScope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(2, await db.Articles.CountAsync());
        Assert.Equal("Первая статья", (await db.Articles.OrderBy(a => a.Id).FirstAsync()).Title);
    }

    [Fact]
    public async Task DeleteArticle_RemovesArticleFromDatabase()
    {
        // Arrange
        var id = await SeedArticles();

        // Act
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            await service.DeleteArticle(id, Ct);
        }

        // Assert
        using var checkScope = _serviceProvider.CreateScope();
        var db = checkScope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Null(await db.Articles.FindAsync(id));
        Assert.Equal(1, await db.Articles.CountAsync());
    }

    [Fact]
    public async Task DeleteArticle_UnknownId_DoesNotChangeDatabase()
    {
        // Arrange
        await SeedArticles();

        // Act + Assert
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => service.DeleteArticle(999, Ct));
        }
        using var checkScope = _serviceProvider.CreateScope();
        var db = checkScope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(2, await db.Articles.CountAsync());
    }

    [Fact]
    public async Task CreateArticle_InvalidData_DoesNotSave()
    {
        // Arrange
        var dto = new CreateArticleDto { Title = "", Content = "Текст", Author = "Автор" };

        // Act + Assert
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            await Assert.ThrowsAsync<ArgumentException>(() => service.CreateArticle(dto, Ct));
        }
        using var checkScope = _serviceProvider.CreateScope();
        var db = checkScope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Empty(await db.Articles.ToListAsync());
    }

    [Fact]
    public async Task UpdateArticle_InvalidData_DoesNotSaveChanges()
    {
        // Arrange
        var id = await SeedArticles();
        var dto = new UpdateArticleDto { Title = "", Content = "Новый текст", Author = "Автор" };

        // Act + Assert
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateArticle(id, dto, Ct));
        }
        using var checkScope = _serviceProvider.CreateScope();
        var db = checkScope.ServiceProvider.GetRequiredService<AppDbContext>();
        var saved = await db.Articles.AsNoTracking().SingleAsync(a => a.Id == id);
        Assert.Equal("Первая статья", saved.Title);
        Assert.Equal("Текст первой статьи", saved.Content);
        Assert.Null(saved.UpdatedAt);
    }

    [Fact]
    public async Task ListArticles_SecondReadUsesLocalCache()
    {
        // Arrange
        var id = await SeedArticles();
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            var first = await service.ListArticles(Ct);
            Assert.Equal(2, first.Count);
        }
        // Прямое изменение БД не сбрасывает кэш сервиса.
        using (var scope = _serviceProvider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var article = await db.Articles.FindAsync(id);
            article!.Title = "Изменено напрямую в БД";
            await db.SaveChangesAsync();
        }

        // Act
        using var checkScope = _serviceProvider.CreateScope();
        var cachedService = checkScope.ServiceProvider.GetRequiredService<IArticleService>();
        var second = await cachedService.ListArticles(Ct);

        // Assert: возвращаются сохранённые в локальном кэше DTO
        Assert.Contains(second, a => a.Id == id && a.Title == "Первая статья");
    }

    [Fact]
    public async Task GetArticleById_SecondReadUsesLocalCache()
    {
        // Arrange
        var id = await SeedArticles();
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            var first = await service.GetArticleById(id, Ct);
            Assert.Equal("Первая статья", first.Title);
        }
        using (var scope = _serviceProvider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            (await db.Articles.FindAsync(id))!.Title = "Значение только в БД";
            await db.SaveChangesAsync();
        }

        // Act
        using var checkScope = _serviceProvider.CreateScope();
        var serviceAgain = checkScope.ServiceProvider.GetRequiredService<IArticleService>();
        var second = await serviceAgain.GetArticleById(id, Ct);

        // Assert
        Assert.Equal("Первая статья", second.Title);
    }

    [Fact]
    public async Task CreateArticle_InvalidatesListCache()
    {
        // Arrange
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            Assert.Empty(await service.ListArticles(Ct));
        }

        // Act
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            await service.CreateArticle(new CreateArticleDto
            {
                Title = "Добавлена", Content = "Текст", Author = "Автор"
            }, Ct);
        }

        // Assert
        using var checkScope = _serviceProvider.CreateScope();
        var checkService = checkScope.ServiceProvider.GetRequiredService<IArticleService>();
        Assert.Single(await checkService.ListArticles(Ct));
    }

    [Fact]
    public async Task UpdateArticle_InvalidatesListAndArticleCache()
    {
        // Arrange
        var id = await SeedArticles();
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            await service.ListArticles(Ct);
            await service.GetArticleById(id, Ct);
        }

        // Act
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            await service.UpdateArticle(id, new UpdateArticleDto
            {
                Title = "Обновлено", Content = "Новый текст", Author = "Автор 2"
            }, Ct);
        }

        // Assert
        using var checkScope = _serviceProvider.CreateScope();
        var checkService = checkScope.ServiceProvider.GetRequiredService<IArticleService>();
        Assert.Equal("Обновлено", (await checkService.GetArticleById(id, Ct)).Title);
        Assert.Contains(await checkService.ListArticles(Ct), a => a.Id == id && a.Title == "Обновлено");
    }

    [Fact]
    public async Task DeleteArticle_InvalidatesListAndArticleCache()
    {
        // Arrange
        var id = await SeedArticles();
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            await service.ListArticles(Ct);
            await service.GetArticleById(id, Ct);
        }

        // Act
        using (var scope = _serviceProvider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            await service.DeleteArticle(id, Ct);
        }

        // Assert
        using var checkScope = _serviceProvider.CreateScope();
        var checkService = checkScope.ServiceProvider.GetRequiredService<IArticleService>();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => checkService.GetArticleById(id, Ct));
        Assert.DoesNotContain(await checkService.ListArticles(Ct), a => a.Id == id);
    }

    private async Task<int> SeedArticles()
    {
        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Articles.AddRange(
            new Article
            {
                Title = "Первая статья", Content = "Текст первой статьи", Author = "Автор 1",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Article
            {
                Title = "Вторая статья", Content = "Текст второй статьи", Author = "Автор 2",
                CreatedAt = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        await db.SaveChangesAsync();
        return await db.Articles.Where(a => a.Title == "Первая статья").Select(a => a.Id).SingleAsync();
    }

    public void Dispose()
    {
        _serviceProvider.Dispose();
    }
}
