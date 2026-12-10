using asp_lesson_introduction.DTO;
using asp_lesson_introduction.Models;
using asp_lesson_introduction.Services;

namespace asp_lesson_introduction.Checks;

public static class ArticleCrudCheck
{
    public static async Task Run(IServiceProvider services)
    {
        var ct = CancellationToken.None;
        var id = 0;
        var createdAt = default(DateTime);

        // Каждый вызов получает новый сервис и новый DbContext.
        async Task WithService(Func<IArticleService, Task> action)
        {
            using var scope = services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IArticleService>();
            await action(service);
        }

        await WithService(async service =>
        {
            var articles = await service.ListArticles(ct);
            Check(articles.Count == 0, "Новая БД пуста");

            var article = await service.CreateArticle(new CreateArticleDto
            {
                Title = "Первая статья",
                Content = "Текст первой статьи",
                Author = "Автор"
            }, ct);

            id = article.Id;
            createdAt = article.CreatedAt;
            Check(id > 0 && createdAt != default && article.UpdatedAt is null,
                "Создание статьи и установка CreatedAt");
        });

        await WithService(async service =>
        {
            var articles = await service.ListArticles(ct);
            Check(articles.Count == 1 && articles[0].Id == id,
                "Получение списка из БД");

            var article = await service.GetArticleById(id, ct);
            Check(article.Title == "Первая статья" && article.Content == "Текст первой статьи"
                && article.Author == "Автор" && article.CreatedAt == createdAt
                && article.UpdatedAt is null, "Получение сохраненной статьи по ID");

            var updated = await service.UpdateArticle(id, new UpdateArticleDto
            {
                Title = "Новый заголовок",
                Content = "Новый текст",
                Author = "Новый автор"
            }, ct);

            Check(updated.Id == id && updated.CreatedAt == createdAt
                && updated.UpdatedAt.HasValue && updated.UpdatedAt.Value >= createdAt,
                "Обновление статьи без изменения Id и CreatedAt");
        });

        DateTime? updatedAt = null;
        await WithService(async service =>
        {
            var article = await service.GetArticleById(id, ct);
            updatedAt = article.UpdatedAt;
            Check(article.Title == "Новый заголовок" && article.Content == "Новый текст"
                && article.Author == "Новый автор" && article.Id == id
                && article.CreatedAt == createdAt && updatedAt.HasValue,
                "Изменения сохранились в БД");
        });

        var invalidDtos = new (string Name, UpdateArticleDto Dto)[]
        {
            ("пустой заголовок", new UpdateArticleDto { Title = " ", Content = "Текст", Author = "Автор" }),
            ("пустой текст", new UpdateArticleDto { Title = "Заголовок", Content = "", Author = "Автор" }),
            ("пустой автор", new UpdateArticleDto { Title = "Заголовок", Content = "Текст", Author = " " }),
            ("слишком длинный заголовок", new UpdateArticleDto { Title = new string('А', Article.TitleMaxLength + 1), Content = "Текст", Author = "Автор" }),
            ("слишком длинное имя автора", new UpdateArticleDto { Title = "Заголовок", Content = "Текст", Author = new string('А', Article.AuthorMaxLength + 1) })
        };

        foreach (var (name, dto) in invalidDtos)
        {
            await WithService(async service =>
            {
                await ExpectException<ArgumentException>(() => service.CreateArticle(new CreateArticleDto
                {
                    Title = dto.Title,
                    Content = dto.Content,
                    Author = dto.Author
                }, ct), $"Ошибка создания: {name}");
            });

            await WithService(async service =>
            {
                await ExpectException<ArgumentException>(() => service.UpdateArticle(id, dto, ct),
                    $"Ошибка обновления: {name}");
            });
        }

        await WithService(async service =>
        {
            var articles = await service.ListArticles(ct);
            var article = await service.GetArticleById(id, ct);
            Check(articles.Count == 1 && article.Title == "Новый заголовок"
                && article.Content == "Новый текст" && article.Author == "Новый автор"
                && article.CreatedAt == createdAt && article.UpdatedAt == updatedAt,
                "Некорректные запросы не изменили БД");

            await service.DeleteArticle(id, ct);
        });

        await WithService(async service =>
        {
            Check((await service.ListArticles(ct)).Count == 0, "Удаление сохранилось в БД");
            await ExpectException<KeyNotFoundException>(() => service.GetArticleById(id, ct),
                "Поиск несуществующего ID");
            await ExpectException<KeyNotFoundException>(() => service.UpdateArticle(id, new UpdateArticleDto
            {
                Title = "Заголовок",
                Content = "Текст",
                Author = "Автор"
            }, ct), "Обновление несуществующего ID");
            await ExpectException<KeyNotFoundException>(() => service.DeleteArticle(id, ct),
                "Удаление несуществующего ID");
        });

        Console.WriteLine("Все проверки CRUD успешно пройдены.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException($"Ошибка проверки: {message}");
        }

        Console.WriteLine($"OK: {message}");
    }

    private static async Task ExpectException<T>(Func<Task> action, string message) where T : Exception
    {
        try
        {
            await action();
        }
        catch (T)
        {
            Console.WriteLine($"OK: {message}");
            return;
        }

        throw new InvalidOperationException($"Ожидалось исключение {typeof(T).Name}: {message}");
    }
}
