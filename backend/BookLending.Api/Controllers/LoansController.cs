using BookLending.Api.DTOs;
using BookLending.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookLending.Api.Controllers;

[ApiController]
[Route("api/loans")]
public class LoansController(ILoanService loanService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LoanDto>>> GetLoans()
    {
        var loans = await loanService.GetLoansAsync();
        return Ok(loans);
    }

    [HttpPost("{loanId}/return")]
    public async Task<ActionResult<LoanDto>> Return(int loanId)
    {
        var loan = await loanService.ReturnAsync(loanId);
        return Ok(loan);
    }
}
