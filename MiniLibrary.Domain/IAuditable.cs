namespace MiniLibrary.Domain;

public interface IAuditable
{
    string? Changes { get; set; }
    DateTime? UpdatedAt { get; set; }
}
