namespace BookLending.Api.Models;

public class Book
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }

    public ICollection<BookCopy> BookCopies { get; set; } = [];
}
