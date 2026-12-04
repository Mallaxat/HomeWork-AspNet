using asp_lesson_introduction.Loggers;
using asp_lesson_introduction.Middleware;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Routes;
using asp_lesson_introduction.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddFile(Path.Combine(builder.Environment.ContentRootPath, "logs.txt"));

builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();
builder.Services.AddSingleton<ProductService>();

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();

app.MapProducts();

// Намеренная ошибка для проверки middleware.
app.MapGet("/error", (HttpContext context) =>
{
    throw new InvalidOperationException("Test exception");
});

// Учебная имитация отказа критически важного компонента.
app.MapGet("/critical", (HttpContext context, ILogger<Program> logger) =>
{
    logger.LogCritical("Critical component failure (simulation): {Method} {Path}",
        context.Request.Method, context.Request.Path);

    return Results.StatusCode(500);
});

app.Run();
