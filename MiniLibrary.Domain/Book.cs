namespace MiniLibrary.Domain;

public class Book : ISoftDeletable, IAuditable
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? Isbn { get; set; }
    public bool IsAvailable { get; set; } = true;
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();

    // ISoftDeletable
    public bool? IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    // IAuditable
    public string? Changes { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
