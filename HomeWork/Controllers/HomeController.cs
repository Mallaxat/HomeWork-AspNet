using HomeWork.Models;
using HomeWork.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace HomeWork.Controllers;

public class HomeController(BookServise servise,ILogger<HomeController> loger):Controller
{
    private const string FANTASY = "Fantasy";
    private const string DETECTIVE = "Detective";
    //маршрутизация
    [HttpGet("/Fantasy")]
    [OutputCache(PolicyName = "FantasyCache")]
    public async Task<IActionResult> Fantasy(CancellationToken ct)
    {
        loger.LogInformation("FantasyController completed");
        var bookFantasy = await servise.GetByGenreAsync(FANTASY,ct);
        //Указываю с какой страницей связать
        return View("~/Pages/Home.cshtml",bookFantasy);
    }
    
    [HttpGet("/Detective")]
    [OutputCache(PolicyName = "DetectiveCache")]
    public async Task<IActionResult> Detective(CancellationToken ct)
    {
        loger.LogInformation("DetectiveController completed");
        var bookDetective = await servise.GetByGenreAsync(DETECTIVE,ct);
        //Указываю с какой страницей связать
        return View("~/Pages/Home.cshtml",bookDetective);
    }
    
    [HttpGet("/Book")]
    public async Task<IActionResult> GetBook([FromQuery(Name = "id")]int? id,CancellationToken ct)
    {
        if (id is not null)
        {
            loger.LogInformation("GetBook completed");
            var book = await servise.GetByIdAsync(id, ct);
            if (book is null) return NotFound();
            //Указываю с какой страницей связать
            return View("~/Pages/Home.cshtml", new List<DTOBook> { book });
        }
        else
        {
            loger.LogInformation("GetBook completed");
            var books = await servise.GetAllAsync(ct);
            //Указываю с какой страницей связать
            return View("~/Pages/Home.cshtml",books);
        }

    }
    [HttpGet("/BookDelete")]
    public async Task<IActionResult> DeleteBook([FromQuery(Name = "id")]int? id,CancellationToken ct)
    {
        loger.LogInformation("DeleteBook completed");

        await servise.DeleteAsync(id, ct);
        var bookAct = await servise.GetAllAsync(ct);
        //Указываю с какой страницей связать
        return View("~/Pages/Home.cshtml",bookAct);
    }

 
    
}