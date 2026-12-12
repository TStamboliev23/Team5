using Microsoft.AspNetCore.Mvc;
using ClassLibrary.Services;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.ConsoleApp.Controllers;

public class GenresController : AppController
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
            Notify(result);
            ViewBag.Name = name;
            return View();
        }

        Notify(result);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var genre = _genreService.GetById(id);

        if (genre == null)
        {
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
            Notify(result);
            return View(new Genre { Id = id, Name = name });
        }

        Notify(result);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var result = _genreService.Delete(id);

        Notify(result);

        return RedirectToAction(nameof(Index));
    }
}