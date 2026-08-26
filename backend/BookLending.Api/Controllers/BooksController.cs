using BookLending.Api.DTOs;
using BookLending.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookLending.Api.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController(IBookService bookService, ILoanService loanService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BookDto>>> GetBooks()
    {
        var books = await bookService.GetBooksAsync();
        return Ok(books);
    }

    [HttpGet("popular")]
    public async Task<ActionResult<IReadOnlyList<BookRankingDto>>> GetPopularBooks()
    {
        var books = await bookService.GetPopularBooksAsync();
        return Ok(books);
    }

    [HttpGet("{bookId}/recommendations")]
    public async Task<ActionResult<IReadOnlyList<BookRankingDto>>> GetRecommendations(int bookId)
    {
        var books = await bookService.GetRecommendationsAsync(bookId);
        return Ok(books);
    }

    [HttpPost("{bookId}/borrow")]
    public async Task<ActionResult<LoanDto>> Borrow(int bookId)
    {
        var loan = await loanService.BorrowAsync(bookId);
        return StatusCode(StatusCodes.Status201Created, loan);
    }
}
