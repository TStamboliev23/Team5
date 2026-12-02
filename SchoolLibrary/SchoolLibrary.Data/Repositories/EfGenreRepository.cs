using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories
{
    public class EfGenreRepository : IGenreRepository
    {
        private readonly LibraryDbContext _context;

        public EfGenreRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public IReadOnlyList<Genre> GetAll()
        {
            return _context.Genres
                .Include(g => g.Books)
                .OrderBy(g => g.Name)
                .ToList();
        }

        public Genre? GetById(int id)
        {
            return _context.Genres
                .Include(g => g.Books)
                .FirstOrDefault(g => g.Id == id);
        }

        public bool NameExists(string name, int? exceptId = null)
        {
            var normalized = name.ToLower();
            return _context.Genres.Any(g =>
                g.Name.ToLower() == normalized &&
                (!exceptId.HasValue || g.Id != exceptId.Value));
        }

        public void Add(Genre genre)
        {
            _context.Genres.Add(genre);
            _context.SaveChanges();
        }

        public void Update(Genre genre)
        {
            _context.Genres.Update(genre);
            _context.SaveChanges();
        }

        public void Delete(Genre genre)
        {
            _context.Genres.Remove(genre);
            _context.SaveChanges();
        }
    }
}