using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Services;
using asp_lesson_introduction.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace asp_lesson_introduction.Controllers.Mvc;

[Route("books")]
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class BookController(IBookService service) : Controller
{
    [HttpGet]
    [OutputCache(PolicyName = Keys.BookListHtmlPolicy)]
    public async Task<IActionResult> Index([FromQuery] string? author, CancellationToken ct)
    {
        List<BookDto> books;
        
        if (author is null)
        {
            books = await service.ListBooks(ct);
        }
        else
        { 
            books = await service.ListAuthorBooks(author, ct);
        }

        return View("BookListView", new BookListViewModel(books, author));
    }

    [HttpGet("{id:int}")]
    [OutputCache(PolicyName = Keys.BookHtmlPolicy)]
    public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var book = await service.GetBookById(id, ct);

            return View("BookDetailsView", book);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("create")]
    [Authorize(Roles = "Admin")]
    public IActionResult CreatePage()
    {
        return View("BookCreateView", new BookCreateDto(string.Empty, string.Empty));
    }

    [HttpPost("create")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromForm] BookCreateDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View("BookCreateView", dto);
        }
        
        var book = await service.CreateBook(dto, ct);

        return RedirectToAction(nameof(Index), ct);
    }
    
    [HttpGet("{id:int}/edit")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EditPage([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var book = await service.GetBookById(id, ct);
            
            return View("BookEditView", book);
        } catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("{id:int}/edit")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit([FromRoute] int id, [FromForm] BookDto dto, CancellationToken ct)
    {
        if (id != dto.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View("BookEditView", dto);
        }

        try
        {
            var book = await service.UpdateBook(dto, ct);
            
            return RedirectToAction(nameof(Index), ct);
        } catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:int}/delete")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        await service.DeleteBook(id, ct);
        
        return RedirectToAction(nameof(Index), ct);
    }
}