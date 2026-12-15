
using System.Net.Mail;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class ReaderService
{
    private readonly IReaderRepository repository;

    public ReaderService(IReaderRepository repository)
    {
        this.repository = repository;
    }

    public List<Reader> GetAll()
    {
        return repository.GetAll();
    }

    public Reader? GetById(int id)
    {
        return repository.GetById(id);
    }

    private OperationResult ValidateReader(
        string firstName,
        string lastName,
        string grade,
        string? email,
        out string normalizedFirstName,
        out string normalizedLastName,
        out string normalizedGrade,
        out string? normalizedEmail)
    {
        normalizedFirstName = firstName.Trim();
        normalizedLastName = lastName.Trim();
        normalizedGrade = grade.Trim().ToUpperInvariant();
        normalizedEmail = email?.Trim();

        if (string.IsNullOrWhiteSpace(normalizedFirstName))
            return OperationResult.Fail("Името е задължително.");

        if (string.IsNullOrWhiteSpace(normalizedLastName))
            return OperationResult.Fail("Фамилията е задължителна.");

        if (string.IsNullOrWhiteSpace(normalizedGrade))
            return OperationResult.Fail("Класът е задължителен.");

        if (normalizedGrade.Length > 5)
            return OperationResult.Fail(
                "Класът не може да бъде по-дълъг от 5 символа.");

        if (string.IsNullOrWhiteSpace(normalizedEmail))
        {
            normalizedEmail = null;
        }
        else
        {
            try
            {
                var mailAddress = new MailAddress(normalizedEmail);

                if (mailAddress.Address != normalizedEmail)
                    return OperationResult.Fail(
                        "Имейлът не е валиден.");
            }
            catch (FormatException)
            {
                return OperationResult.Fail(
                    "Имейлът не е валиден.");
            }
        }

        return OperationResult.Ok("Данните са валидни.");
    }

    public OperationResult Create(
        string firstName,
        string lastName,
        string grade,
        string? email)
    {
        var validation = ValidateReader(
            firstName,
            lastName,
            grade,
            email,
            out var normalizedFirstName,
            out var normalizedLastName,
            out var normalizedGrade,
            out var normalizedEmail);

        if (!validation.Success)
            return validation;

        var reader = new Reader
        {
            FirstName = normalizedFirstName,
            LastName = normalizedLastName,
            Grade = normalizedGrade,
            Email = normalizedEmail
        };

        repository.Add(reader);

        return OperationResult.Ok(
            "Читателят беше добавен успешно.");
    }

    public OperationResult Update(
        int id,
        string firstName,
        string lastName,
        string grade,
        string? email)
    {
        var reader = repository.GetById(id);

        if (reader == null)
            return OperationResult.Fail(
                "Читателят не беше намерен.");

        var validation = ValidateReader(
            firstName,
            lastName,
            grade,
            email,
            out var normalizedFirstName,
            out var normalizedLastName,
            out var normalizedGrade,
            out var normalizedEmail);

        if (!validation.Success)
            return validation;

        reader.FirstName = normalizedFirstName;
        reader.LastName = normalizedLastName;
        reader.Grade = normalizedGrade;
        reader.Email = normalizedEmail;

        repository.Update(reader);

        return OperationResult.Ok(
            "Читателят беше редактиран успешно.");
    }

    public OperationResult Delete(int id)
    {
        var reader = repository.GetById(id);

        if (reader == null)
            return OperationResult.Fail(
                "Читателят не беше намерен.");

        int activeLoans = reader.Loans.Count(
            loan => loan.ReturnDate == null);

        if (activeLoans > 0)
            return OperationResult.Fail(
                $"Читателят не може да бъде изтрит, защото държи {activeLoans} невърнати книги.");

        repository.Delete(reader);

        return OperationResult.Ok(
            "Читателят беше изтрит успешно.");
    }
}
