using System.ComponentModel.DataAnnotations;

namespace MiniLibrary.Application.DTOs.Book;

public class CreateBookRequestDto
{
    [Required]
    [MinLength(1)]
    public string Title { get; set; } = string.Empty;

    public string? Author { get; set; }
    public string? Isbn { get; set; }
}
