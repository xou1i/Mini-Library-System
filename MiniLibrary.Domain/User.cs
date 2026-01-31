namespace MiniLibrary.Domain;

public class User : ISoftDeletable, IAuditable
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();

    // ISoftDeletable
    public bool? IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    // IAuditable
    public string? Changes { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
