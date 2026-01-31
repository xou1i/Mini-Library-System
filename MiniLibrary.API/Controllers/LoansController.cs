using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniLibrary.Application.DTOs.Common;
using MiniLibrary.Application.DTOs.Loan;
using MiniLibrary.Application.Services;

namespace MiniLibrary.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;

    public LoansController(ILoanService loanService)
    {
        _loanService = loanService;
    }

    private int? GetUserIdFromJwt()
    {
        var userIdClaim = User.FindFirst("UserId")?.Value;
        return int.TryParse(userIdClaim, out var id) ? id : null;
    }

    /// <summary>Borrow a book. UserId is taken from JWT, not from request body.</summary>
    /// <param name="request">BookId to borrow.</param>
    /// <response code="201">Loan created.</response>
    /// <response code="400">Book not available or invalid.</response>
    /// <response code="401">Unauthorized.</response>
    [HttpPost("borrow")]
    [ProducesResponseType(typeof(ApiResponse<LoanDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<LoanDto>>> Borrow([FromBody] BorrowBookRequestDto request, CancellationToken cancellationToken)
    {
        var userId = GetUserIdFromJwt();
        if (userId == null)
            return Unauthorized(ApiResponse<LoanDto>.Fail("User id not found in token."));

        if (request == null)
            return BadRequest(ApiResponse<LoanDto>.Fail("Request body is required."));

        var loan = await _loanService.BorrowBookAsync(userId.Value, request.BookId, cancellationToken);
        if (loan == null)
            return BadRequest(ApiResponse<LoanDto>.Fail("Book not found or not available."));

        return StatusCode(StatusCodes.Status201Created, ApiResponse<LoanDto>.Ok(loan));
    }

    /// <summary>Get paginated loans. If authenticated as Customer, only their loans; Admin can see all.</summary>
    /// <param name="page">Page number.</param>
    /// <param name="pageSize">Page size.</param>
    /// <param name="userId">Optional filter by user (Admin only).</param>
    /// <response code="200">Returns paginated loans.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResultDto<LoanDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResultDto<LoanDto>>>> GetLoans(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? userId = null,
        CancellationToken cancellationToken = default)
    {
        var currentUserId = GetUserIdFromJwt();
        // If not Admin, force filter by current user
        var isAdmin = User.IsInRole("Admin");
        var filterUserId = isAdmin && userId.HasValue ? userId : currentUserId;

        var result = await _loanService.GetLoansAsync(page, pageSize, filterUserId, cancellationToken);
        return Ok(ApiResponse<PagedResultDto<LoanDto>>.Ok(result));
    }
}
