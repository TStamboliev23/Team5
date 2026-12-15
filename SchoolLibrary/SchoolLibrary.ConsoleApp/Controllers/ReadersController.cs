
using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Services;
using SchoolLibrary.ConsoleApp.Models;

namespace SchoolLibrary.ConsoleApp.Controllers;

public class ReadersController : AppController
{
    private readonly ReaderService _service;

    public ReadersController(ReaderService service)
    {
        _service = service;
    }

    // GET /Readers
    public IActionResult Index()
    {
        var readers = _service.GetAll();

        return View(readers);
    }

    // GET /Readers/Details/5
    public IActionResult Details(int id)
    {
        var reader = _service.GetById(id);

        if (reader == null)
            return NotFound();

        return View(reader);
    }

    // GET /Readers/Create
    [HttpGet]
    public IActionResult Create()
    {
        var model = new ReaderFormModel();

        return View(model);
    }

    // POST /Readers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ReaderFormModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = _service.Create(
            model.FirstName,
            model.LastName,
            model.Grade,
            model.Email
        );

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);

            return View(model);
        }

        Notify(result);

        return RedirectToAction(nameof(Index));
    }

    // GET /Readers/Edit/5
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var reader = _service.GetById(id);

        if (reader == null)
            return NotFound();

        var model = new ReaderFormModel
        {
            Id = reader.Id,
            FirstName = reader.FirstName,
            LastName = reader.LastName,
            Grade = reader.Grade,
            Email = reader.Email
        };

        return View(model);
    }

    // POST /Readers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(ReaderFormModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = _service.Update(
            model.Id,
            model.FirstName,
            model.LastName,
            model.Grade,
            model.Email
        );

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);

            return View(model);
        }

        Notify(result);

        return RedirectToAction(
            nameof(Details),
            new { id = model.Id }
        );
    }

    // GET /Readers/Delete/5
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var reader = _service.GetById(id);

        if (reader == null)
            return NotFound();

        return View(reader);
    }

    // POST /Readers/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var result = _service.Delete(id);

        Notify(result);

        if (!result.Success)
        {
            return RedirectToAction(
                nameof(Details),
                new { id }
            );
        }

        return RedirectToAction(nameof(Index));
    }
}
