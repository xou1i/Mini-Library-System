using MiniLibrary.Application.DTOs.Loan;
using MiniLibrary.Application.DTOs.Common;

namespace MiniLibrary.Application.Services;

public interface ILoanService
{
    Task<LoanDto?> BorrowBookAsync(int userId, int bookId, CancellationToken cancellationToken = default);
    Task<PagedResultDto<LoanDto>> GetLoansAsync(int page, int pageSize, int? userId = null, CancellationToken cancellationToken = default);
}
