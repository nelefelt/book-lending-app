namespace BookLending.Api.DTOs;

public class LoanDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public required string BookTitle { get; set; }
    public int BookCopyId { get; set; }
    public DateTime BorrowedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
}
