using System.Collections.Generic;
using SchoolLibrary.Data.Models;
using System.Collections.Generic;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public interface IBookRepository
{
    List<BookListItem> GetList(string? search);
    Book? GetById(int id);

    void Add(Book book);
    void Update(Book book);
    void Delete(Book book);

    int CountActiveLoans(int bookId);
}