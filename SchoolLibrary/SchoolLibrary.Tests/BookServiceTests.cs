using System;
using System.Collections.Generic;
using System.Linq;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;
using SchoolLibrary.Services;
using Xunit;

namespace SchoolLibrary.Tests;

public class BookServiceTests
{
    private sealed class FakeBookRepository : IBookRepository
    {
        private readonly List<Book> _books = new();
        private readonly Dictionary<int, int> _activeLoansByBookId = new();
        private int _nextId = 1;

        public void SeedBook(Book book, int activeLoans = 0)
        {
            if (book.Id == 0)
                book.Id = _nextId++;
            else if (book.Id >= _nextId)
                _nextId = book.Id + 1;

            _books.Add(book);
            _activeLoansByBookId[book.Id] = activeLoans;
        }

        public List<BookListItem> GetList(string? search)
        {
            var query = _books.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(b =>
                    b.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    b.Author.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            return query.Select(b => new BookListItem
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author
            }).ToList();
        }

        public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

        public void Add(Book book)
        {
            if (book.Id == 0)
                book.Id = _nextId++;
            _books.Add(book);
            _activeLoansByBookId.TryAdd(book.Id, 0);
        }

        public void Update(Book book)
        {
            var index = _books.FindIndex(b => b.Id == book.Id);
            if (index >= 0)
                _books[index] = book;
        }

        public void Delete(Book book)
        {
            _books.RemoveAll(b => b.Id == book.Id);
            _activeLoansByBookId.Remove(book.Id);
        }

        public int CountActiveLoans(int bookId) =>
            _activeLoansByBookId.TryGetValue(bookId, out var count) ? count : 0;
    }

    private sealed class FakeGenreRepository : IGenreRepository
    {
        private readonly List<Genre> _genres = new();
        private int _nextId = 1;

        public void AddGenreId(int id, string? name = null)
        {
            if (_genres.Any(g => g.Id == id))
                return;

            if (id >= _nextId)
                _nextId = id + 1;

            _genres.Add(new Genre
            {
                Id = id,
                Name = name ?? $"Genre {id}"
            });
        }

        public IReadOnlyList<Genre> GetAll() => _genres.AsReadOnly();

        public Genre? GetById(int id) => _genres.FirstOrDefault(g => g.Id == id);

        public bool NameExists(string name, int? excludeId = null) =>
            _genres.Any(g =>
                g.Id != excludeId &&
                string.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase));

        public void Add(Genre genre)
        {
            if (genre.Id == 0)
                genre.Id = _nextId++;
            else if (genre.Id >= _nextId)
                _nextId = genre.Id + 1;

            _genres.Add(genre);
        }

        public void Update(Genre genre)
        {
            var index = _genres.FindIndex(g => g.Id == genre.Id);
            if (index >= 0)
                _genres[index] = genre;
        }

        public void Delete(Genre genre)
        {
            _genres.RemoveAll(g => g.Id == genre.Id);
        }
    }

    private static (BookService Service, FakeBookRepository Books, FakeGenreRepository Genres) CreateSut()
    {
        var books = new FakeBookRepository();
        var genres = new FakeGenreRepository();
        genres.AddGenreId(1);
        var service = new BookService(books, genres);
        return (service, books, genres);
    }

    [Fact]
    public void SearchBooks_WithSearchTerm_ReturnsMatchingBooks()
    {
        var (service, books, _) = CreateSut();
        books.SeedBook(new Book { Title = "Под игото", Author = "Иван Вазов", Year = 1894, TotalCopies = 3, GenreId = 1 });
        books.SeedBook(new Book { Title = "1984", Author = "Джордж Оруел", Year = 1949, TotalCopies = 2, GenreId = 1 });

        var result = service.SearchBooks("Вазов");

        Assert.Single(result);
        Assert.Equal("Под игото", result[0].Title);
    }

    [Fact]
    public void GetBook_WhenExists_ReturnsBook()
    {
        var (service, books, _) = CreateSut();
        books.SeedBook(new Book { Id = 5, Title = "Тютюн", Author = "Димитър Димов", Year = 1951, TotalCopies = 2, GenreId = 1 });

        var book = service.GetBook(5);

        Assert.NotNull(book);
        Assert.Equal("Тютюн", book!.Title);
    }

    [Fact]
    public void GetBook_WhenMissing_ReturnsNull()
    {
        var (service, _, _) = CreateSut();

        var book = service.GetBook(999);

        Assert.Null(book);
    }

    [Fact]
    public void Create_WithValidData_AddsBookAndReturnsSuccess()
    {
        var (service, books, _) = CreateSut();

        var result = service.Create("  Дюн  ", "  Франк Хърбърт  ", 1965, 2, 1);

        Assert.True(result.Success);
        Assert.Equal("Книгата беше добавена успешно.", result.Message);
        var saved = Assert.Single(books.GetList(null));
        Assert.Equal("Дюн", saved.Title);
        Assert.Equal("Франк Хърбърт", saved.Author);
    }

    [Fact]
    public void Create_WithEmptyTitle_FailsValidation()
    {
        var (service, books, _) = CreateSut();

        var result = service.Create("", "Автор", 2000, 1, 1);

        Assert.False(result.Success);
        Assert.Equal("Заглавието е задължително.", result.Message);
        Assert.Empty(books.GetList(null));
    }

    [Fact]
    public void Create_WithWhitespaceTitle_FailsValidation()
    {
        var (service, books, _) = CreateSut();

        var result = service.Create("   ", "Автор", 2000, 1, 1);

        Assert.False(result.Success);
        Assert.Equal("Заглавието е задължително.", result.Message);
        Assert.Empty(books.GetList(null));
    }

    [Fact]
    public void Create_WithEmptyAuthor_FailsValidation()
    {
        var (service, books, _) = CreateSut();

        var result = service.Create("Заглавие", "", 2000, 1, 1);

        Assert.False(result.Success);
        Assert.Equal("Авторът е задължителен.", result.Message);
        Assert.Empty(books.GetList(null));
    }

    [Fact]
    public void Create_WithWhitespaceAuthor_FailsValidation()
    {
        var (service, books, _) = CreateSut();

        var result = service.Create("Заглавие", "   ", 2000, 1, 1);

        Assert.False(result.Success);
        Assert.Equal("Авторът е задължителен.", result.Message);
        Assert.Empty(books.GetList(null));
    }

    [Fact]
    public void Create_WithYearBefore1450_FailsValidation()
    {
        var (service, _, _) = CreateSut();

        var result = service.Create("Заглавие", "Автор", 1449, 1, 1);

        Assert.False(result.Success);
        Assert.Equal($"Годината трябва да бъде между 1450 и {DateTime.Now.Year}.", result.Message);
    }

    [Fact]
    public void Create_WithFutureYear_FailsValidation()
    {
        var (service, _, _) = CreateSut();

        var result = service.Create("Заглавие", "Автор", 2099, 1, 1);

        Assert.False(result.Success);
        Assert.Equal($"Годината трябва да бъде между 1450 и {DateTime.Now.Year}.", result.Message);
    }

    [Fact]
    public void Create_WithZeroCopies_FailsValidation()
    {
        var (service, _, _) = CreateSut();

        var result = service.Create("Заглавие", "Автор", 2000, 0, 1);

        Assert.False(result.Success);
        Assert.Equal("Книгата трябва да има поне едно копие.", result.Message);
    }

    [Fact]
    public void Create_WithNegativeCopies_FailsValidation()
    {
        var (service, _, _) = CreateSut();

        var result = service.Create("Заглавие", "Автор", 2000, -2, 1);

        Assert.False(result.Success);
        Assert.Equal("Книгата трябва да има поне едно копие.", result.Message);
    }

    [Fact]
    public void Create_WithNonExistentGenre_FailsValidation()
    {
        var (service, _, _) = CreateSut();

        var result = service.Create("Заглавие", "Автор", 2000, 1, 999);

        Assert.False(result.Success);
        Assert.Equal("Избраният жанр не съществува.", result.Message);
    }

    [Fact]
    public void Update_WhenBookDoesNotExist_ReturnsNotFound()
    {
        var (service, _, _) = CreateSut();

        var result = service.Update(999, "Заглавие", "Автор", 2000, 2, 1);

        Assert.False(result.Success);
        Assert.Equal("Книгата не беше намерена.", result.Message);
    }

    [Fact]
    public void Update_WhenCopiesLessThanActiveLoans_Fails()
    {
        var (service, books, _) = CreateSut();
        books.SeedBook(new Book { Id = 1, Title = "1984", Author = "Оруел", Year = 1949, TotalCopies = 3, GenreId = 1 }, activeLoans: 2);

        var result = service.Update(1, "1984", "Оруел", 1949, 1, 1);

        Assert.False(result.Success);
        Assert.Equal("Броят копия не може да бъде по-малък от броя на заетите копия (2).", result.Message);
    }

    [Fact]
    public void Update_WithValidData_UpdatesBookAndReturnsSuccess()
    {
        var (service, books, _) = CreateSut();
        books.SeedBook(new Book { Id = 1, Title = "Старо", Author = "Стар автор", Year = 1990, TotalCopies = 3, GenreId = 1 }, activeLoans: 1);

        var result = service.Update(1, "  Ново заглавие  ", "  Нов автор  ", 2001, 2, 1);

        Assert.True(result.Success);
        Assert.Equal("Книгата беше редактирана успешно.", result.Message);
        var updated = service.GetBook(1)!;
        Assert.Equal("Ново заглавие", updated.Title);
        Assert.Equal("Нов автор", updated.Author);
        Assert.Equal(2, updated.TotalCopies);
    }

    [Fact]
    public void Delete_WhenBookDoesNotExist_ReturnsNotFound()
    {
        var (service, _, _) = CreateSut();

        var result = service.Delete(999);

        Assert.False(result.Success);
        Assert.Equal("Книгата не беше намерена.", result.Message);
    }

    [Fact]
    public void Delete_WhenHasActiveLoans_Fails()
    {
        var (service, books, _) = CreateSut();
        books.SeedBook(new Book { Id = 1, Title = "Дюн", Author = "Хърбърт", Year = 1965, TotalCopies = 2, GenreId = 1 }, activeLoans: 2);

        var result = service.Delete(1);

        Assert.False(result.Success);
        Assert.Equal("Книгата не може да бъде изтрита, защото има 2 невърнати заемания.", result.Message);
        Assert.NotNull(service.GetBook(1));
    }

    [Fact]
    public void Delete_WhenNoActiveLoans_DeletesBookAndReturnsSuccess()
    {
        var (service, books, _) = CreateSut();
        books.SeedBook(new Book { Id = 1, Title = "Дюн", Author = "Хърбърт", Year = 1965, TotalCopies = 2, GenreId = 1 }, activeLoans: 0);

        var result = service.Delete(1);

        Assert.True(result.Success);
        Assert.Equal("Книгата беше изтрита успешно.", result.Message);
        Assert.Null(service.GetBook(1));
    }
}