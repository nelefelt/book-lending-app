using BookLending.Api.DTOs;

namespace BookLending.Api.Services;

public interface IBookService
{
    Task<IReadOnlyList<BookDto>> GetBooksAsync();
    Task<IReadOnlyList<BookRankingDto>> GetPopularBooksAsync();
    Task<IReadOnlyList<BookRankingDto>> GetRecommendationsAsync(int bookId);
}
