namespace MiniLibrary.Application.DTOs.Loan;

/// <summary>
/// UserId is taken from JWT, not from request body.
/// This DTO only carries the book to borrow.
/// </summary>
public class BorrowBookRequestDto
{
    public int BookId { get; set; }
}
