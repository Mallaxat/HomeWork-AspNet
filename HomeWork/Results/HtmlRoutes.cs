namespace asp_lesson_introduction.Results;

public static class HtmlRoutes
{
    public static void MapHome(this IEndpointRouteBuilder app)
    {
        const string homePage =
            """
                <!DOCTYPE html>
                <html lang="ru">
                <head>
                <meta charset="UTF-8">
                    <title>Домашняя страница</title>
                </head>
                <body>
                <h1>Добро пожаловать на домашнюю страницу!</h1>
                </body>
                </html>
            """;

        // использование собственного результата для отправки HTML
        app.MapGet("/", () => CustomResults.Html(homePage));
    }
}