namespace MiniLibrary.Domain;

public class Loan : IAuditable
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public DateTime BorrowedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }

    // IAuditable
    public string? Changes { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
