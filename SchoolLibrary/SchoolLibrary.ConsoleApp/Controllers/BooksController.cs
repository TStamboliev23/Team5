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
        IReadOnlyList<Book> books = Array.Empty<Book>();
        return View(books);
    }
}