using Microsoft.AspNetCore.Mvc;
using ClassLibrary.Services;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;
public class GenresController : Controller
{
    private readonly GenreService _genreService;

    public GenresController(GenreService genreService)
    {
        _genreService = genreService;
    }

    public IActionResult Index()
    {
        var genres = _genreService.GetAll();
        return View(genres);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(string name)
    {
        var result = _genreService.Create(name);

        if (!result.Success)
        {
            TempData["Error"] = result.Message;
            ViewBag.Name = name;
            return View();
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var genre = _genreService.GetById(id);
        if (genre == null)
        {
            TempData["Error"] = "Жанрът не е намерен.";
            return RedirectToAction(nameof(Index));
        }

        return View(genre);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, string name)
    {
        var result = _genreService.Rename(id, name);

        if (!result.Success)
        {
            TempData["Error"] = result.Message;
            return View(new Genre { Id = id, Name = name });
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var result = _genreService.Delete(id);

        if (result.Success)
            TempData["Success"] = result.Message;
        else
            TempData["Error"] = result.Message;

        return RedirectToAction(nameof(Index));
    }
}