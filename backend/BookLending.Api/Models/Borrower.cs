namespace BookLending.Api.Models;

public class Borrower
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public ICollection<Loan> Loans { get; set; } = [];
}
