using System.Collections.Generic;
using SchoolLibrary.Data.Repositories;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;

namespace ClassLibrary.Services
{
    public class GenreService
    {
        private readonly IGenreRepository _genreRepository;

        public GenreService(IGenreRepository genreRepository)
        {
            _genreRepository = genreRepository;
        }

        public IEnumerable<Genre> GetAll() => _genreRepository.GetAll();

        public Genre? GetById(int id) => _genreRepository.GetById(id);

        public OperationResult Create(string? name)
        {
            var validation = ValidateName(name);
            if (!validation.Success)
                return validation;

            string cleanName = name!.Trim();

            if (_genreRepository.NameExists(cleanName))
                return OperationResult.Fail($"Жанр с име „{cleanName}“ вече съществува.");

            var genre = new Genre { Name = cleanName };
            _genreRepository.Add(genre);

            return OperationResult.Ok($"Жанрът „{cleanName}“ беше добавен успешно.");
        }

        public OperationResult Rename(int id, string? name)
        {
            var genre = _genreRepository.GetById(id);
            if (genre == null)
                return OperationResult.Fail("Жанрът не е намерен.");

            var validation = ValidateName(name);
            if (!validation.Success)
                return validation;

            string cleanName = name!.Trim();

            if (_genreRepository.NameExists(cleanName, exceptId: id))
                return OperationResult.Fail($"Вече съществува друг жанр с име „{cleanName}“.");

            genre.Name = cleanName;
            _genreRepository.Update(genre);

            return OperationResult.Ok($"Жанрът беше преименуван на „{cleanName}“.");
        }

        public OperationResult Delete(int id)
        {
            var genre = _genreRepository.GetById(id);
            if (genre == null)
                return OperationResult.Fail("Жанрът не е намерен.");

            int booksCount = genre.Books?.Count ?? 0;
            if (booksCount > 0)
                return OperationResult.Fail($"Жанрът „{genre.Name}“ не може да бъде изтрит, защото в него има {booksCount} книги.");

            _genreRepository.Delete(genre);
            return OperationResult.Ok($"Жанрът „{genre.Name}“ беше изтрит успешно.");
        }

        private OperationResult ValidateName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return OperationResult.Fail("Името на жанра е задължително.");

            if (name.Trim().Length > 50)
                return OperationResult.Fail("Името на жанра не може да надвишава 50 символа.");

            return OperationResult.Ok(string.Empty);
        }
    }
}
