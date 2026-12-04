using asp_lesson_introduction;
using asp_lesson_introduction.Middlewares;
using asp_lesson_introduction.Session;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    // Одна минута для удобной проверки истечения сессии.
    options.IdleTimeout = TimeSpan.FromMinutes(1);
    options.Cookie.Name = "OurSessionId";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

var app = builder.Build();

app.UseItemsMiddlewares();
app.UseSession();

// Задание 1. HttpContext.Items.
app.Map("/", async (HttpContext context) =>
{
    var requestId = context.Items[ContextItemsKeys.RequestIdKey];
    await context.Response.WriteAsync($"Home. Request ID: {requestId}");
});

app.Map("/info", async (HttpContext context) =>
{
    var requestId = context.Items[ContextItemsKeys.RequestIdKey];
    await context.Response.WriteAsync($"Info. Request ID: {requestId}");
});

// Задание 2. Cookies.
app.UseCookieMiddlewares();

// Задание 3. Session. Добавление товара.
app.Map("/cart/add", async (HttpContext context) =>
{
    if (!int.TryParse(context.Request.Query["id"].ToString(), out var id) || id <= 0)
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsync("Invalid product ID");
        return;
    }

    var cartId = GetCartId(context.Session);
    var products = context.Session.Get<List<int>>("products") ?? new List<int>();

    products.Add(id);
    context.Session.Set("products", products);

    await context.Response.WriteAsync($"Cart ID: {cartId}. Product {id} added");
});

// Просмотр корзины.
app.Map("/cart", async (HttpContext context) =>
{
    var cartId = GetCartId(context.Session);
    var products = context.Session.Get<List<int>>("products") ?? new List<int>();

    var text = products.Count == 0 ? "empty" : string.Join(", ", products);
    await context.Response.WriteAsync($"Cart ID: {cartId}. Products: {text}");
});

// Очистка списка товаров без удаления идентификатора корзины.
app.Map("/cart/clear", async (HttpContext context) =>
{
    var cartId = GetCartId(context.Session);
    context.Session.Set("products", new List<int>());

    await context.Response.WriteAsync($"Cart ID: {cartId}. Cart cleared");
});

// Счётчик посещений этого маршрута в рамках сессии.
app.Map("/visits", async (HttpContext context) =>
{
    var visits = context.Session.Get<int>("visits") + 1;
    context.Session.Set("visits", visits);

    await context.Response.WriteAsync($"Visits: {visits}");
});

app.Run();

// Создание идентификатора корзины при первом обращении к ней.
static string GetCartId(ISession session)
{
    var cartId = session.Get<string>("cartId");

    if (cartId == null)
    {
        cartId = Guid.NewGuid().ToString();
        session.Set("cartId", cartId);
        session.Set("products", new List<int>());
    }

    return cartId;
}
