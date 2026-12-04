namespace asp_lesson_introduction.Results;

// собственный результат для отправки HTML-содержимого пользователю
public class HtmlResult(string htmlContent) : IResult
{
    // действие для отправки содержимого в соответствии с текущий типом результата
    public async Task ExecuteAsync(HttpContext context)
    {
        context.Response.ContentType = "text/html; charset=utf-8";
        
        await context.Response.WriteAsync(htmlContent);
    }
}