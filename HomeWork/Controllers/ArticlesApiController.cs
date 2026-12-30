using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using asp_lesson_introduction;
using asp_lesson_introduction.DTO;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Mvc;

namespace asp_lesson_introduction.Controllers;

[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/articles")]
public class ArticlesApiController(IArticleService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ArticleDto>>> ListArticles(CancellationToken ct)
    {
        var articles = await service.ListArticles(ct);
        return Ok(articles);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ArticleDto>> Details([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var article = await service.GetArticleById(id, ct);
            return Ok(article);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult<ArticleDto>> CreateArticle([FromBody] CreateArticleDto dto, CancellationToken ct)
    {
        try
        {
            var article = await service.CreateArticle(dto, ct);
            return CreatedAtAction(nameof(Details), new { id = article.Id }, article);
        }
        catch (ArgumentException e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateArticle([FromRoute] int id, [FromBody] UpdateArticleDto dto, CancellationToken ct)
    {
        try
        {
            await service.UpdateArticle(id, dto, ct);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteArticle([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            await service.DeleteArticle(id, ct);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
