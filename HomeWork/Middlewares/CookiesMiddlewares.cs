namespace asp_lesson_introduction.Middlewares;

public static class CookiesMiddlewares
{
    private const string ThemeCookieKey = "theme";
    private const string DefaultTheme = "light";

    public static void UseCookieMiddlewares(this WebApplication app)
    {
        // Задание 2. Сохранение темы.
        app.Map("/theme/save", async (HttpContext context) =>
        {
            var theme = context.Request.Query["theme"].ToString();

            if (theme != "light" && theme != "dark")
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Use light or dark");
                return;
            }

            context.Response.Cookies.Append(ThemeCookieKey, theme, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly = true,
                // На localhost используется HTTP, при HTTPS cookie будет Secure.
                Secure = context.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Path = "/"
            });

            await context.Response.WriteAsync($"Theme saved: {theme}");
        });

        // Чтение текущей темы.
        app.Map("/theme", async (HttpContext context) =>
        {
            var theme = context.Request.Cookies[ThemeCookieKey];

            if (theme != "light" && theme != "dark")
            {
                theme = DefaultTheme;
            }

            await context.Response.WriteAsync($"Current theme: {theme}");
        });

        // Удаление cookie и возврат темы по умолчанию.
        app.Map("/theme/delete", async (HttpContext context) =>
        {
            context.Response.Cookies.Delete(ThemeCookieKey, new CookieOptions
            {
                HttpOnly = true,
                Secure = context.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Path = "/"
            });

            await context.Response.WriteAsync($"Theme deleted. Current theme: {DefaultTheme}");
        });
    }
}
