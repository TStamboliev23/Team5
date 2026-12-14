using System;
using System.ComponentModel.DataAnnotations;

namespace SchoolLibrary.ConsoleApp.Models;

public class BookFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Заглавието е задължително.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Авторът е задължителен.")]
    public string Author { get; set; } = string.Empty;

    [CustomValidation(typeof(BookFormModel), nameof(ValidateYear))]
    public int Year { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Книгата трябва да има поне едно копие.")]
    public int TotalCopies { get; set; } = 1;

    [Range(1, int.MaxValue,
        ErrorMessage = "Моля, изберете жанр.")]
    public int GenreId { get; set; }

    public static ValidationResult? ValidateYear(
        int year,
        ValidationContext context)
    {
        if (year < 1450 || year > DateTime.Now.Year)
        {
            return new ValidationResult(
                $"Годината трябва да бъде между 1450 и {DateTime.Now.Year}.");
        }

        return ValidationResult.Success;
    }
}