using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace asp_lesson_introduction.Controllers.Api;

[ApiController]
[Route("api/books")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class BookApiController(IBookService service) : ControllerBase
{
    [HttpGet]
    [OutputCache(PolicyName = Keys.BookListApiPolicy)]
    public async Task<ActionResult<List<BookDto>>> ListBooks([FromQuery] string? author, CancellationToken ct)
    {
        List<BookDto> books;
        
        if (author is not null)
        {
            books = await service.ListAuthorBooks(author, ct);
        }
        else
        {
            books = await service.ListBooks(ct);
        }
        
        return Ok(books);
    }
    
    [HttpGet("{id:int}")]
    [OutputCache(PolicyName = Keys.BookApiPolicy)]
    public async Task<ActionResult<BookDto>> Details([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var book = await service.GetBookById(id, ct);
            
            return Ok(book);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
    
    [HttpPost("create")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> CreateBook([FromBody] BookCreateDto dto, CancellationToken ct)
    {
        var book = await service.CreateBook(dto, ct);

        return CreatedAtAction(nameof(Details), new { id = book.Id }, book);
    }
    
    [HttpPut("edit")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<BookDto>>> UpdateBook(BookDto dto, CancellationToken ct)
    {
        try
        {
            var book = await service.UpdateBook(dto, ct);
            
            return Ok(book);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
    
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}/delete")]
    public async Task<ActionResult> DeleteBook([FromRoute] int id, CancellationToken ct)
    {
        if (await service.DeleteBook(id, ct))
        {
            return NoContent();
        }
        
        return NotFound();
    }
}