namespace BookLending.Api.Exceptions;

public class BookNotFoundException(int bookId)
    : Exception($"Book with id {bookId} was not found.");
