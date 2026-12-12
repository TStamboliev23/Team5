
using System.Collections.Generic;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class BookService
{
    private readonly IBookRepository repository;
    private readonly IGenreRepository genreRepository;

    public BookService(
        IBookRepository repository,
        IGenreRepository genreRepository)
    {
        this.repository = repository;
        this.genreRepository = genreRepository;
    }

    public List<BookListItem> SearchBooks(string? search)
    {
        return repository.GetList(search);
    }

    public Book? GetBook(int id)
    {
        return repository.GetById(id);
    }

    private OperationResult ValidateBook(
        string title,
        string author,
        int year,
        int totalCopies,
        int genreId)
    {
        title = title.Trim();
        author = author.Trim();

        if (string.IsNullOrWhiteSpace(title))
            return OperationResult.Fail("Заглавието е задължително.");

        if (string.IsNullOrWhiteSpace(author))
            return OperationResult.Fail("Авторът е задължителен.");

        if (year < 1450 || year > DateTime.Now.Year)
            return OperationResult.Fail(
                $"Годината трябва да бъде между 1450 и {DateTime.Now.Year}.");

        if (totalCopies < 1)
            return OperationResult.Fail(
                "Книгата трябва да има поне едно копие.");

        if (genreRepository.GetById(genreId) == null)
            return OperationResult.Fail(
                "Избраният жанр не съществува.");

        return OperationResult.Ok("Данните са валидни.");
    }

    public OperationResult Create(
        string title,
        string author,
        int year,
        int totalCopies,
        int genreId)
    {
        var validation = ValidateBook(
            title, author, year, totalCopies, genreId);

        if (!validation.Success)
            return validation;

        var book = new Book
        {
            Title = title.Trim(),
            Author = author.Trim(),
            Year = year,
            TotalCopies = totalCopies,
            GenreId = genreId
        };

        repository.Add(book);

        return OperationResult.Ok("Книгата беше добавена успешно.");
    }

    public OperationResult Update(
        int id,
        string title,
        string author,
        int year,
        int totalCopies,
        int genreId)
    {
        var book = repository.GetById(id);

        if (book == null)
            return OperationResult.Fail("Книгата не беше намерена.");

        var validation = ValidateBook(
            title, author, year, totalCopies, genreId);

        if (!validation.Success)
            return validation;

        int activeLoans = repository.CountActiveLoans(id);

        if (totalCopies < activeLoans)
            return OperationResult.Fail(
                $"Броят копия не може да бъде по-малък от броя на заетите копия ({activeLoans}).");

        book.Title = title.Trim();
        book.Author = author.Trim();
        book.Year = year;
        book.TotalCopies = totalCopies;
        book.GenreId = genreId;

        repository.Update(book);

        return OperationResult.Ok("Книгата беше редактирана успешно.");
    }
    
    public OperationResult Delete(int id)
    {
        var book = repository.GetById(id);

        if (book == null)
            return OperationResult.Fail("Книгата не беше намерена.");

        int activeLoans = repository.CountActiveLoans(id);

        if (activeLoans > 0)
            return OperationResult.Fail(
                $"Книгата не може да бъде изтрита, защото има {activeLoans} невърнати заемания.");

        repository.Delete(book);

        return OperationResult.Ok("Книгата беше изтрита успешно.");
    }
}
