using BookLending.Api;
using BookLending.Api.Data;
using BookLending.Api.Exceptions;
using BookLending.Api.Models;
using BookLending.Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BookLending.Api.Tests;

public class LoanServiceTests
{
    [Fact]
    public async Task BorrowAsync_WhenCopyIsAvailable_CreatesActiveLoan()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var book = new Book { Title = "Test Book", Author = "Test Author" };
        var copy = new BookCopy { Book = book };
        var borrower = new Borrower { Id = CurrentBorrower.Id, Name = "Anna" };

        context.AddRange(book, copy, borrower);
        await context.SaveChangesAsync();

        var service = new LoanService(context);

        var result = await service.BorrowAsync(book.Id);

        var loan = await context.Loans.SingleAsync();
        Assert.Equal(copy.Id, loan.BookCopyId);
        Assert.Equal(CurrentBorrower.Id, loan.BorrowerId);
        Assert.Null(loan.ReturnedAt);

        Assert.Equal(book.Id, result.BookId);
        Assert.Equal(copy.Id, result.BookCopyId);
    }

    [Fact]
    public async Task BorrowAsync_WhenNoCopyIsAvailable_ThrowsBookUnavailableException()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var book = new Book { Title = "Test Book", Author = "Test Author" };
        var copy = new BookCopy { Book = book };
        var borrower = new Borrower { Id = CurrentBorrower.Id, Name = "Anna" };
        var activeLoan = new Loan
        {
            BookCopy = copy,
            BorrowerId = CurrentBorrower.Id,
            BorrowedAt = DateTime.UtcNow,
            ReturnedAt = null,
        };

        context.AddRange(book, copy, borrower, activeLoan);
        await context.SaveChangesAsync();

        var service = new LoanService(context);

        await Assert.ThrowsAsync<BookUnavailableException>(
            () => service.BorrowAsync(book.Id));
    }

    [Fact]
    public async Task ReturnAsync_WhenLoanIsActive_ReturnsLoan()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var book = new Book { Title = "Test Book", Author = "Test Author" };
        var copy = new BookCopy { Book = book };
        var borrower = new Borrower { Id = CurrentBorrower.Id, Name = "Anna" };
        var loan = new Loan
        {
            BookCopy = copy,
            BorrowerId = CurrentBorrower.Id,
            BorrowedAt = DateTime.UtcNow,
            ReturnedAt = null,
        };

        context.AddRange(book, copy, borrower, loan);
        await context.SaveChangesAsync();

        var service = new LoanService(context);

        var result = await service.ReturnAsync(loan.Id);

        Assert.NotNull(result.ReturnedAt);
        Assert.Equal(loan.Id, result.Id);
        Assert.Equal(book.Id, result.BookId);
        Assert.Equal(copy.Id, result.BookCopyId);

        var persisted = await context.Loans.AsNoTracking().SingleAsync();
        Assert.NotNull(persisted.ReturnedAt);
    }

    [Fact]
    public async Task ReturnAsync_WhenLoanIsAlreadyReturned_ThrowsLoanAlreadyReturnedException()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var book = new Book { Title = "Test Book", Author = "Test Author" };
        var copy = new BookCopy { Book = book };
        var borrower = new Borrower { Id = CurrentBorrower.Id, Name = "Anna" };
        var loan = new Loan
        {
            BookCopy = copy,
            BorrowerId = CurrentBorrower.Id,
            BorrowedAt = DateTime.UtcNow.AddDays(-2),
            ReturnedAt = DateTime.UtcNow.AddDays(-1),
        };

        context.AddRange(book, copy, borrower, loan);
        await context.SaveChangesAsync();

        var service = new LoanService(context);

        await Assert.ThrowsAsync<LoanAlreadyReturnedException>(
            () => service.ReturnAsync(loan.Id));
    }

    [Fact]
    public async Task BorrowAsync_WhenTwoRequestsCompeteForLastCopy_OnlyOneLoanIsCreated()
    {
        var databasePath = Path.Combine(
            Path.GetTempPath(),
            $"book-lending-{Guid.NewGuid():N}.db");
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={databasePath};Default Timeout=5")
            .Options;

        try
        {
            int bookId;
            int copyId;

            await using (var setupContext = new AppDbContext(options))
            {
                await setupContext.Database.EnsureCreatedAsync();

                var book = new Book { Title = "Test Book", Author = "Test Author" };
                var copy = new BookCopy { Book = book };
                var borrower = new Borrower { Id = CurrentBorrower.Id, Name = "Anna" };

                setupContext.AddRange(book, copy, borrower);
                await setupContext.SaveChangesAsync();

                bookId = book.Id;
                copyId = copy.Id;
            }

            await using var context1 = new AppDbContext(options);
            await using var context2 = new AppDbContext(options);
            var service1 = new LoanService(context1);
            var service2 = new LoanService(context2);

            var firstAttempt = service1.BorrowAsync(bookId);
            var secondAttempt = service2.BorrowAsync(bookId);

            var outcomes = await Task.WhenAll(
                GetOutcome(firstAttempt),
                GetOutcome(secondAttempt));

            // Verify the business invariant: only one active loan can exist for the last copy,
            // regardless of whether the losing request is rejected before or during persistence.
            Assert.Equal(1, outcomes.Count(outcome => outcome is null));
            var failure = Assert.Single(outcomes, outcome => outcome is not null);
            Assert.IsType<BookUnavailableException>(failure);

            await using var verifyContext = new AppDbContext(options);
            var activeLoans = await verifyContext.Loans
                .Where(loan => loan.BookCopyId == copyId && loan.ReturnedAt == null)
                .ToListAsync();

            Assert.Single(activeLoans);
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(databasePath);
            File.Delete(databasePath + "-wal");
            File.Delete(databasePath + "-shm");
        }

        static async Task<Exception?> GetOutcome(Task attempt)
        {
            try
            {
                await attempt;
                return null;
            }
            catch (Exception exception)
            {
                return exception;
            }
        }
    }
}
