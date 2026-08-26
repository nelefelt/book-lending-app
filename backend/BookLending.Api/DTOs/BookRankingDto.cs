namespace BookLending.Api.DTOs;

public class BookRankingDto
{
    public int BookId { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public int BorrowCount { get; set; }
}
