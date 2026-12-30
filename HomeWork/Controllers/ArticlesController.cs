using asp_lesson_introduction;
using Microsoft.AspNetCore.OutputCaching;
using asp_lesson_introduction.DTO;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace asp_lesson_introduction.Controllers;

[Route("articles")]
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class ArticlesController(IArticleService service) : Controller
{
    [HttpGet]
    [OutputCache(PolicyName = Keys.ListHtmlPolicy)]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var articles = await service.ListArticles(ct);
        return View("ArticleListView", articles);
    }

    [HttpGet("{id:int}")]
    [OutputCache(PolicyName = Keys.DetailsHtmlPolicy)]
    public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var article = await service.GetArticleById(id, ct);
            return View("ArticleDetailsView", article);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("create")]
    public IActionResult CreatePage()
    {
        return View("ArticleCreateView", new CreateArticleDto());
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromForm] CreateArticleDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View("ArticleCreateView", dto);
        }

        try
        {
            await service.CreateArticle(dto, ct);
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException e)
        {
            ModelState.AddModelError(string.Empty, e.Message);
            return View("ArticleCreateView", dto);
        }
    }

    [HttpGet("{id:int}/edit")]
    public async Task<IActionResult> EditPage([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var article = await service.GetArticleById(id, ct);
            return View("ArticleEditView", article);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("{id:int}/edit")]
    public async Task<IActionResult> Edit([FromRoute] int id, [FromForm] ArticleDto dto, CancellationToken ct)
    {
        if (id != dto.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View("ArticleEditView", dto);
        }

        try
        {
            await service.UpdateArticle(id, new UpdateArticleDto
            {
                Title = dto.Title,
                Content = dto.Content,
                Author = dto.Author
            }, ct);
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException e)
        {
            ModelState.AddModelError(string.Empty, e.Message);
            return View("ArticleEditView", dto);
        }
    }

    [HttpPost("{id:int}/delete")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            await service.DeleteArticle(id, ct);
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
