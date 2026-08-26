using BookLending.Api.DTOs;

namespace BookLending.Api.Services;

public interface ILoanService
{
    Task<IReadOnlyList<LoanDto>> GetLoansAsync();
    Task<LoanDto> BorrowAsync(int bookId);
    Task<LoanDto> ReturnAsync(int loanId);
}
