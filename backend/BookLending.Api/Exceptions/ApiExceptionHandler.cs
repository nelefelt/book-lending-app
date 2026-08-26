using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BookLending.Api.Exceptions;

public class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            BookNotFoundException => (
                StatusCodes.Status404NotFound,
                "Book not found",
                exception.Message),
            BookUnavailableException => (
                StatusCodes.Status409Conflict,
                "Book unavailable",
                exception.Message),
            LoanNotFoundException => (
                StatusCodes.Status404NotFound,
                "Loan not found",
                exception.Message),
            LoanAlreadyReturnedException => (
                StatusCodes.Status409Conflict,
                "Loan already returned",
                exception.Message),
            _ => (
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred",
                "An unexpected error occurred.")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception");
        }

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail
            },
            cancellationToken);

        return true;
    }
}
