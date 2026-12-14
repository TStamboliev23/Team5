using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;
using System;

namespace SchoolLibrary.Data.Repositories
{
    public class EfBookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;

        public EfBookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public List<BookListItem> GetList(string? search)
        {
            var query = _context.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(b => b.Title.Contains(term) || b.Author.Contains(term));
            }

            return query
                .OrderBy(b => b.Title)
                .Select(b => new BookListItem
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Year = b.Year,
                    GenreName = b.Genre.Name,
                    TotalCopies = b.TotalCopies,
                    AvailableCopies = b.TotalCopies - b.Loans.Count(l => l.ReturnDate == null)
                })
                .ToList();
        }

        public Book? GetById(int id)
        {
            return _context.Books
                .Include(b => b.Genre)
                .FirstOrDefault(b => b.Id == id);
        }

        public void Add(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void Update(Book book)
        {
            _context.SaveChanges();
        }

        public void Delete(Book book)
        {
            _context.Books.Remove(book);
            _context.SaveChanges();
        }

        public int CountActiveLoans(int bookId)
        {
            return _context.Loans
                .Count(l => l.BookId == bookId && l.ReturnDate == null);
        }
    }
}