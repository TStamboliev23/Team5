using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;
using ClassLibrary.Services;
using SchoolLibrary.ConsoleApp.Models;
namespace SchoolLibrary.ConsoleApp.Controllers;

public class BooksController : AppController
{
    private readonly BookService _service;
    private readonly GenreService _genreService;

    public BooksController(
        BookService service,
        GenreService genreService)
    {
        _service = service;
        _genreService = genreService;
    }

    // Зареждане на жанровете за падащото меню
    private void LoadGenres(int? selectedGenreId = null)
    {
        ViewBag.Genres = new SelectList(
            _genreService.GetAll(),
            "Id",
            "Name",
            selectedGenreId
        );
    }

    // GET /Books
    public IActionResult Index(string? search)
    {
        var books = _service.SearchBooks(search);
        return View(books);
    }

    // GET /Books/Details/5
    public IActionResult Details(int id)
    {
        var book = _service.GetBook(id);

        if (book == null)
            return NotFound();

        return View(book);
    }

    // GET /Books/Create
    [HttpGet]
    public IActionResult Create()
    {
        var model = new BookFormModel
        {
            Year = DateTime.Now.Year,
            TotalCopies = 1
        };

        LoadGenres();

        return View(model);
    }

    // POST /Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(BookFormModel model)
    {
        if (!ModelState.IsValid)
        {
            LoadGenres(model.GenreId);
            return View(model);
        }

        var result = _service.Create(
            model.Title,
            model.Author,
            model.Year,
            model.TotalCopies,
            model.GenreId
        );

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            LoadGenres(model.GenreId);
            return View(model);
        }

        Notify(result);

        return RedirectToAction(nameof(Index));
    }

    // GET /Books/Edit/5
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var book = _service.GetBook(id);

        if (book == null)
            return NotFound();

        var model = new BookFormModel
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Year = book.Year,
            TotalCopies = book.TotalCopies,
            GenreId = book.GenreId
        };

        LoadGenres(model.GenreId);

        return View(model);
    }

    // POST /Books/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(BookFormModel model)
    {
        if (!ModelState.IsValid)
        {
            LoadGenres(model.GenreId);
            return View(model);
        }

        var result = _service.Update(
            model.Id,
            model.Title,
            model.Author,
            model.Year,
            model.TotalCopies,
            model.GenreId
        );

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            LoadGenres(model.GenreId);
            return View(model);
        }

        Notify(result);

        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    // GET /Books/Delete/5
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var book = _service.GetBook(id);

        if (book == null)
            return NotFound();

        return View(book);
    }

    // POST /Books/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var result = _service.Delete(id);

        Notify(result);

        return RedirectToAction(nameof(Index));
    }
}
