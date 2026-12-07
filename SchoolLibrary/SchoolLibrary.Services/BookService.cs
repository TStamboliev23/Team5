using System.Collections.Generic;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class BookService
{
    private readonly IBookRepository repository;

    public BookService(IBookRepository repository)
    {
        this.repository = repository;
    }

    public List<BookListItem> SearchBooks(string? search)
    {
        return repository.GetList(search);
    }

    public Book? GetBook(int id)
    {
        return repository.GetById(id);
    }
}
