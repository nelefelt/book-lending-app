namespace BookLending.Api.Exceptions;

public class LoanAlreadyReturnedException()
    : Exception("This loan has already been returned.");
