using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;

namespace SchoolLibrary.ConsoleApp.Controllers;

public class BooksController : Controller
{
    private readonly BookService _service;

    public BooksController(BookService service)
    {
        _service = service;
    }

    // GET /Books
    public IActionResult Index()
    {
        var books = _service.SearchBooks(null);
        return View(books);
    }
}