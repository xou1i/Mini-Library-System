using Microsoft.EntityFrameworkCore;
using MiniLibrary.Application.DTOs.Loan;
using MiniLibrary.Application.DTOs.Common;
using MiniLibrary.Application.Services;
using MiniLibrary.Domain;
using MiniLibrary.Infrastructure.Data;

namespace MiniLibrary.Infrastructure.Services;

public class LoanService : ILoanService
{
    private readonly AppDbContext _db;

    public LoanService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<LoanDto?> BorrowBookAsync(int userId, int bookId, CancellationToken cancellationToken = default)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == bookId, cancellationToken);
        if (book == null || !book.IsAvailable)
            return null;

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user == null)
            return null;

        var loan = new Loan
        {
            UserId = userId,
            BookId = bookId,
            BorrowedAt = DateTime.UtcNow
        };
        book.IsAvailable = false;
        _db.Loans.Add(loan);
        await _db.SaveChangesAsync(cancellationToken);

        return new LoanDto
        {
            Id = loan.Id,
            UserId = loan.UserId,
            BookId = loan.BookId,
            BookTitle = book.Title,
            BorrowedAt = loan.BorrowedAt
        };
    }

    public async Task<PagedResultDto<LoanDto>> GetLoansAsync(int page, int pageSize, int? userId = null, CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var query = _db.Loans.AsNoTracking()
            .Include(l => l.Book)
            .OrderByDescending(l => l.BorrowedAt)
            .AsQueryable();

        if (userId.HasValue)
            query = query.Where(l => l.UserId == userId.Value);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new LoanDto
            {
                Id = l.Id,
                UserId = l.UserId,
                BookId = l.BookId,
                BookTitle = l.Book.Title,
                BorrowedAt = l.BorrowedAt,
                ReturnedAt = l.ReturnedAt
            })
            .ToListAsync(cancellationToken);

        return new PagedResultDto<LoanDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
