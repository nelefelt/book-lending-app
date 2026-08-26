namespace BookLending.Api.Exceptions;

public class BookUnavailableException()
    : Exception("No copy is available for this book.");
