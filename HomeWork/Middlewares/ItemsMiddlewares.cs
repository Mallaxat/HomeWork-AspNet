namespace asp_lesson_introduction.Middlewares;

public static class ItemsMiddlewares
{
    public static void UseItemsMiddlewares(this IApplicationBuilder app)
    {
        var logger = app.ApplicationServices.GetRequiredService<ILoggerFactory>()
            .CreateLogger("ItemsMiddlewares");

        // Задание 1. Первый middleware сохраняет данные запроса.
        app.Use(async (context, next) =>
        {
            context.Items[ContextItemsKeys.RequestIdKey] = Guid.NewGuid().ToString();
            context.Items[ContextItemsKeys.StartTimeKey] = DateTime.UtcNow;

            try
            {
                await next(context);
            }
            finally
            {
                var startTime = (DateTime)context.Items[ContextItemsKeys.StartTimeKey]!;
                var duration = DateTime.UtcNow - startTime;

                logger.LogInformation("Request {RequestId}: {Method} {Path}, {Duration} ms",
                    context.Items[ContextItemsKeys.RequestIdKey],
                    context.Request.Method,
                    context.Request.Path,
                    duration.TotalMilliseconds);
            }
        });

        // Второй middleware добавляет идентификатор в заголовок ответа.
        app.Use(async (context, next) =>
        {
            if (context.Items.TryGetValue(ContextItemsKeys.RequestIdKey, out var requestId))
            {
                context.Response.Headers["X-Request-Id"] = (string)requestId!;
            }

            await next(context);
        });
    }
}
