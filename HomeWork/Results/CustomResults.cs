namespace asp_lesson_introduction.Results;

// класс со статическими методами для создания кастомных результатов
public static class CustomResults
{
    // метод создания результата для отправки HTML-содержимого
    public static IResult Html(string htmlContent) => new HtmlResult(htmlContent);
}