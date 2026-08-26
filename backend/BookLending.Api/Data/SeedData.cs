using BookLending.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookLending.Api.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Books.AnyAsync())
        {
            return;
        }

        var books = CreateBooks();
        var borrowers = CreateBorrowers();

        context.Books.AddRange(books);
        context.Borrowers.AddRange(borrowers);
        await context.SaveChangesAsync();

        context.Loans.AddRange(CreateLoans(books, borrowers));
        await context.SaveChangesAsync();
    }

    private static List<Book> CreateBooks() =>
    [
        Book("The Great Gatsby", "F. Scott Fitzgerald", copies: 4),
        Book("1984", "George Orwell", copies: 3),
        Book("Pride and Prejudice", "Jane Austen", copies: 3),
        Book("The Hobbit", "J.R.R. Tolkien", copies: 2),
        Book("Dune", "Frank Herbert", copies: 3),
        Book("Murder on the Orient Express", "Agatha Christie", copies: 2),
        Book("The Alchemist", "Paulo Coelho", copies: 4),
        Book("Norwegian Wood", "Haruki Murakami", copies: 2),
    ];

    private static Book Book(string title, string author, int copies) =>
        new()
        {
            Title = title,
            Author = author,
            BookCopies = Enumerable.Range(0, copies).Select(_ => new BookCopy()).ToList(),
        };

    private static List<Borrower> CreateBorrowers() =>
    [
        new() { Name = "Anna Andersson" },
        new() { Name = "Erik Eriksson" },
        new() { Name = "Maria Nilsson" },
        new() { Name = "Johan Johansson" },
        new() { Name = "Sara Svensson" },
    ];

    private static List<Loan> CreateLoans(List<Book> books, List<Borrower> borrowers)
    {
        var anna = borrowers[0];
        var erik = borrowers[1];
        var maria = borrowers[2];
        var johan = borrowers[3];
        var sara = borrowers[4];

        var gatsby = books[0];
        var nineteen84 = books[1];
        var pride = books[2];
        var hobbit = books[3];
        var dune = books[4];
        var murder = books[5];
        var alchemist = books[6];
        var norwegian = books[7];

        var loans = new List<Loan>();

        // The Great Gatsby — most borrowed; ~7 day average reading time.
        loans.AddRange(
        [
            Completed(Copy(gatsby, 0), erik, borrowedDaysAgo: 90, returnedDaysAgo: 83),
            Completed(Copy(gatsby, 1), maria, borrowedDaysAgo: 80, returnedDaysAgo: 72),
            Completed(Copy(gatsby, 2), johan, borrowedDaysAgo: 70, returnedDaysAgo: 63),
            Completed(Copy(gatsby, 3), sara, borrowedDaysAgo: 65, returnedDaysAgo: 58),
            Completed(Copy(gatsby, 0), anna, borrowedDaysAgo: 60, returnedDaysAgo: 53),
            Completed(Copy(gatsby, 1), erik, borrowedDaysAgo: 55, returnedDaysAgo: 47),
            Completed(Copy(gatsby, 2), maria, borrowedDaysAgo: 45, returnedDaysAgo: 38),
            Completed(Copy(gatsby, 3), johan, borrowedDaysAgo: 40, returnedDaysAgo: 33),
        ]);

        // 1984 — frequently borrowed together with Gatsby and The Alchemist.
        loans.AddRange(
        [
            Completed(Copy(nineteen84, 0), erik, borrowedDaysAgo: 88, returnedDaysAgo: 78),
            Completed(Copy(nineteen84, 1), maria, borrowedDaysAgo: 75, returnedDaysAgo: 65),
            Completed(Copy(nineteen84, 2), sara, borrowedDaysAgo: 50, returnedDaysAgo: 40),
            Completed(Copy(nineteen84, 0), anna, borrowedDaysAgo: 35, returnedDaysAgo: 25),
            Completed(Copy(nineteen84, 1), johan, borrowedDaysAgo: 30, returnedDaysAgo: 20),
        ]);

        // The Alchemist — short loans (~5 days) and strong overlap with Gatsby borrowers.
        loans.AddRange(
        [
            Completed(Copy(alchemist, 0), maria, borrowedDaysAgo: 85, returnedDaysAgo: 80),
            Completed(Copy(alchemist, 1), sara, borrowedDaysAgo: 78, returnedDaysAgo: 73),
            Completed(Copy(alchemist, 2), erik, borrowedDaysAgo: 68, returnedDaysAgo: 63),
            Completed(Copy(alchemist, 3), johan, borrowedDaysAgo: 58, returnedDaysAgo: 53),
            Completed(Copy(alchemist, 0), anna, borrowedDaysAgo: 48, returnedDaysAgo: 43),
            Completed(Copy(alchemist, 1), sara, borrowedDaysAgo: 38, returnedDaysAgo: 33),
        ]);

        // The Hobbit + Dune — shared fantasy/sci-fi readers (Erik, Maria, Johan).
        loans.AddRange(
        [
            Completed(Copy(hobbit, 0), erik, borrowedDaysAgo: 100, returnedDaysAgo: 86),
            Completed(Copy(hobbit, 1), maria, borrowedDaysAgo: 72, returnedDaysAgo: 58),
            Completed(Copy(hobbit, 0), johan, borrowedDaysAgo: 42, returnedDaysAgo: 28),
            Completed(Copy(dune, 0), erik, borrowedDaysAgo: 95, returnedDaysAgo: 81),
            Completed(Copy(dune, 1), maria, borrowedDaysAgo: 68, returnedDaysAgo: 54),
            Completed(Copy(dune, 2), johan, borrowedDaysAgo: 52, returnedDaysAgo: 38),
        ]);

        // Pride and Prejudice — lighter overlap for recommendations.
        loans.AddRange(
        [
            Completed(Copy(pride, 0), sara, borrowedDaysAgo: 60, returnedDaysAgo: 52),
            Completed(Copy(pride, 1), anna, borrowedDaysAgo: 45, returnedDaysAgo: 37),
            Completed(Copy(pride, 2), maria, borrowedDaysAgo: 32, returnedDaysAgo: 24),
        ]);

        // Less popular titles — still enough history for ranking variety.
        loans.AddRange(
        [
            Completed(Copy(murder, 0), sara, borrowedDaysAgo: 55, returnedDaysAgo: 48),
            Completed(Copy(norwegian, 0), johan, borrowedDaysAgo: 50, returnedDaysAgo: 42),
        ]);

        // Active loans — ReturnedAt null; each copy has at most one active loan.
        loans.AddRange(
        [
            Active(Copy(gatsby, 1), anna, borrowedDaysAgo: 5),
            Active(Copy(nineteen84, 2), erik, borrowedDaysAgo: 3),
            Active(Copy(alchemist, 2), maria, borrowedDaysAgo: 7),
            Active(Copy(hobbit, 1), johan, borrowedDaysAgo: 2),
        ]);

        return loans;
    }

    private static BookCopy Copy(Book book, int index) => book.BookCopies.ElementAt(index);

    private static DateTime DaysAgo(int days) => DateTime.UtcNow.Date.AddDays(-days);

    private static Loan Completed(
        BookCopy copy,
        Borrower borrower,
        int borrowedDaysAgo,
        int returnedDaysAgo) =>
        new()
        {
            BookCopy = copy,
            Borrower = borrower,
            BorrowedAt = DaysAgo(borrowedDaysAgo),
            ReturnedAt = DaysAgo(returnedDaysAgo),
        };

    private static Loan Active(BookCopy copy, Borrower borrower, int borrowedDaysAgo) =>
        new()
        {
            BookCopy = copy,
            Borrower = borrower,
            BorrowedAt = DaysAgo(borrowedDaysAgo),
            ReturnedAt = null,
        };
}
