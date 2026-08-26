namespace BookLending.Api.Models;

public class Loan
{
    public int Id { get; set; }

    public int BookCopyId { get; set; }
    public BookCopy BookCopy { get; set; } = null!;

    public int BorrowerId { get; set; }
    public Borrower Borrower { get; set; } = null!;

    public DateTime BorrowedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
}
