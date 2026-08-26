using BookLending.Api.Data;
using BookLending.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BookLending.Api.Services;

public class BookService(AppDbContext context) : IBookService
{
    public async Task<IReadOnlyList<BookRankingDto>> GetPopularBooksAsync()
    {
        return await context.Books
            .Select(book => new BookRankingDto
            {
                BookId = book.Id,
                Title = book.Title,
                Author = book.Author,
                BorrowCount = book.BookCopies.Sum(copy => copy.Loans.Count())
            })
            .OrderByDescending(book => book.BorrowCount)
            .Take(5)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<BookRankingDto>> GetRecommendationsAsync(int bookId)
    {
        var borrowerIds = context.Loans
            .Where(loan => loan.BookCopy.BookId == bookId)
            .Select(loan => loan.BorrowerId);

        return await context.Loans
            .Where(loan => borrowerIds.Contains(loan.BorrowerId))
            .Where(loan => loan.BookCopy.BookId != bookId)
            .GroupBy(loan => new
            {
                loan.BookCopy.BookId,
                loan.BookCopy.Book.Title,
                loan.BookCopy.Book.Author
            })
            .Select(group => new BookRankingDto
            {
                BookId = group.Key.BookId,
                Title = group.Key.Title,
                Author = group.Key.Author,
                BorrowCount = group.Count()
            })
            .OrderByDescending(book => book.BorrowCount)
            .Take(5)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<BookDto>> GetBooksAsync()
    {
        var books = await context.Books
            .Select(book => new
            {
                book.Id,
                book.Title,
                book.Author,
                TotalCopies = book.BookCopies.Count(),
                BorrowedCopies = book.BookCopies.Count(copy =>
                    copy.Loans.Any(loan => loan.ReturnedAt == null)),
            })
            .Select(book => new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                TotalCopies = book.TotalCopies,
                BorrowedCopies = book.BorrowedCopies,
                AvailableCopies = book.TotalCopies - book.BorrowedCopies,
            })
            .ToListAsync();

        var estimatedDaysByBookId = await GetEstimatedReadingDaysByBookAsync();

        foreach (var book in books)
        {
            book.EstimatedReadingDays = estimatedDaysByBookId.TryGetValue(book.Id, out var days)
                ? days
                : null;
        }

        return books;
    }

    // Calculate reading-time estimates in memory because SQLite cannot translate the DateTime duration calculation to SQL.
    private async Task<Dictionary<int, int>> GetEstimatedReadingDaysByBookAsync()
    {
        var completedLoans = await context.Loans
            .Where(loan => loan.ReturnedAt != null)
            .Select(loan => new
            {
                loan.BookCopy.BookId,
                loan.BorrowedAt,
                ReturnedAt = loan.ReturnedAt!.Value
            })
            .ToListAsync();

        return completedLoans
            .GroupBy(loan => loan.BookId)
            .ToDictionary(
                group => group.Key,
                group => (int)Math.Round(
                    group.Average(loan => (loan.ReturnedAt - loan.BorrowedAt).TotalDays)));
    }
}
