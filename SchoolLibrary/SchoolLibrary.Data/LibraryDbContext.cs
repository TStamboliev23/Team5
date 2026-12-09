using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

        public DbSet<Genre> Genres => Set<Genre>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Reader> Readers => Set<Reader>();
        public DbSet<Loan> Loans => Set<Loan>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Genre>().Property(g => g.Name).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Genre>().HasIndex(g => g.Name).IsUnique();

            modelBuilder.Entity<Book>().Property(b => b.Title).IsRequired().HasMaxLength(200);
            modelBuilder.Entity<Book>().Property(b => b.Author).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Book>().ToTable(t => t.HasCheckConstraint("CK_Book_TotalCopies", "[TotalCopies] >= 1"));
            modelBuilder.Entity<Book>().HasOne(b => b.Genre).WithMany(g => g.Books).HasForeignKey(b => b.GenreId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reader>().Property(r => r.FirstName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Reader>().Property(r => r.LastName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Reader>().Property(r => r.Grade).IsRequired().HasMaxLength(5);
            modelBuilder.Entity<Reader>().Property(r => r.Email).HasMaxLength(256);

            modelBuilder.Entity<Loan>().ToTable(t => t.HasCheckConstraint("CK_Loan_DueDate", "[DueDate] >= [LoanDate]"));

            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Класика" },
                new Genre { Id = 2, Name = "Фантастика" },
                new Genre { Id = 3, Name = "История" },
                new Genre { Id = 4, Name = "Програмиране" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Под игото", Author = "Иван Вазов", Year = 1894, TotalCopies = 3, GenreId = 1 },
                new Book { Id = 2, Title = "1984", Author = "Джордж Оруел", Year = 1949, TotalCopies = 1, GenreId = 2 },
                new Book { Id = 3, Title = "Дюн", Author = "Франк Хърбърт", Year = 1965, TotalCopies = 2, GenreId = 2 },
                new Book { Id = 4, Title = "Записки по българските въстания", Author = "Захари Стоянов", Year = 1884, TotalCopies = 2, GenreId = 3 },
                new Book { Id = 5, Title = "Чист код", Author = "Робърт Мартин", Year = 2008, TotalCopies = 2, GenreId = 4 },
                new Book { Id = 6, Title = "Тютюн", Author = "Димитър Димов", Year = 1951, TotalCopies = 2, GenreId = 1 },
                new Book { Id = 7, Title = "Фондацията", Author = "Айзък Азимов", Year = 1951, TotalCopies = 2, GenreId = 2 },
                new Book { Id = 8, Title = "Кратка история на почти всичко", Author = "Бил Брайсън", Year = 2003, TotalCopies = 1, GenreId = 3 },
                new Book { Id = 9, Title = "C# в дълбочина", Author = "Джон Скийт", Year = 2019, TotalCopies = 2, GenreId = 4 },
                new Book { Id = 10, Title = "Железният светилник", Author = "Димитър Талев", Year = 1952, TotalCopies = 3, GenreId = 1 }
            );

            modelBuilder.Entity<Reader>().HasData(
                new Reader { Id = 1, FirstName = "Мария", LastName = "Иванова", Grade = "11А", Email = "maria@school.bg" },
                new Reader { Id = 2, FirstName = "Георги", LastName = "Петров", Grade = "10Б", Email = "georgi@school.bg" },
                new Reader { Id = 3, FirstName = "Елена", LastName = "Димитрова", Grade = "12А", Email = null },
                new Reader { Id = 4, FirstName = "Николай", LastName = "Тодоров", Grade = "9В", Email = null },
                new Reader { Id = 5, FirstName = "София", LastName = "Георгиева", Grade = "11Б", Email = "sofia@school.bg" }
            );

            modelBuilder.Entity<Loan>().HasData(
                new Loan { Id = 1, BookId = 2, ReaderId = 1, LoanDate = new DateTime(2026, 11, 15), DueDate = new DateTime(2026, 12, 20), ReturnDate = null },
                new Loan { Id = 2, BookId = 1, ReaderId = 2, LoanDate = new DateTime(2026, 9, 1), DueDate = new DateTime(2026, 9, 15), ReturnDate = null },
                new Loan { Id = 3, BookId = 5, ReaderId = 3, LoanDate = new DateTime(2026, 10, 1), DueDate = new DateTime(2026, 10, 15), ReturnDate = new DateTime(2026, 10, 12) }
            );
        }
    }
}