using BookLending.Api.Exceptions;
using BookLending.Api;
using BookLending.Api.Data;
using BookLending.Api.DTOs;
using BookLending.Api.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BookLending.Api.Services;

public class LoanService(AppDbContext context) : ILoanService
{
    // SQLite unique index constraint error code
    private const int SqliteConstraintUniqueErrorCode = 2067;

    public async Task<IReadOnlyList<LoanDto>> GetLoansAsync()
    {
        return await context.Loans
            .Where(loan => loan.BorrowerId == CurrentBorrower.Id)
            .OrderByDescending(loan => loan.ReturnedAt == null)
            .ThenByDescending(loan => loan.BorrowedAt)
            .Select(loan => new LoanDto
            {
                Id = loan.Id,
                BookId = loan.BookCopy.BookId,
                BookTitle = loan.BookCopy.Book.Title,
                BookCopyId = loan.BookCopyId,
                BorrowedAt = loan.BorrowedAt,
                ReturnedAt = loan.ReturnedAt,
            })
            .ToListAsync();
    }

    public async Task<LoanDto> BorrowAsync(int bookId)
    {
        var book = await context.Books.FindAsync(bookId);
        if (book is null)
        {
            throw new BookNotFoundException(bookId);
        }

        var availableCopy = await context.BookCopies
            .Where(copy => copy.BookId == bookId)
            .Where(copy => !copy.Loans.Any(loan => loan.ReturnedAt == null))
            .FirstOrDefaultAsync();

        if (availableCopy is null)
        {
            throw new BookUnavailableException();
        }

        var loan = new Loan
        {
            BookCopy = availableCopy,
            BorrowerId = CurrentBorrower.Id,
            BorrowedAt = DateTime.UtcNow,
            ReturnedAt = null,
        };

        context.Loans.Add(loan);

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsActiveLoanConstraintViolation(ex))
        {
            throw new BookUnavailableException();
        }

        return new LoanDto
        {
            Id = loan.Id,
            BookId = book.Id,
            BookTitle = book.Title,
            BookCopyId = availableCopy.Id,
            BorrowedAt = loan.BorrowedAt,
            ReturnedAt = loan.ReturnedAt,
        };
    }

    public async Task<LoanDto> ReturnAsync(int loanId)
    {
        var loan = await context.Loans
            .Include(l => l.BookCopy)
                .ThenInclude(copy => copy.Book)
            .FirstOrDefaultAsync(l => l.Id == loanId);

        if (loan is null || loan.BorrowerId != CurrentBorrower.Id)
        {
            throw new LoanNotFoundException(loanId);
        }

        if (loan.ReturnedAt is not null)
        {
            throw new LoanAlreadyReturnedException();
        }

        loan.ReturnedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        return new LoanDto
        {
            Id = loan.Id,
            BookId = loan.BookCopy.BookId,
            BookTitle = loan.BookCopy.Book.Title,
            BookCopyId = loan.BookCopyId,
            BorrowedAt = loan.BorrowedAt,
            ReturnedAt = loan.ReturnedAt,
        };
    }

    // Handles the race condition where another request borrows the same copy before this one is saved.
    private static bool IsActiveLoanConstraintViolation(DbUpdateException exception) =>
        exception.InnerException is SqliteException sqlite
        && sqlite.SqliteExtendedErrorCode == SqliteConstraintUniqueErrorCode
        && sqlite.Message.Contains("BookCopyId", StringComparison.Ordinal);
}
