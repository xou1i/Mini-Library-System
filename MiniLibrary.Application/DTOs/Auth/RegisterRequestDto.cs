using System.ComponentModel.DataAnnotations;
using MiniLibrary.Domain;

namespace MiniLibrary.Application.DTOs.Auth;

public class RegisterRequestDto
{
    [Required]
    [MinLength(2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    [RegularExpression(@"^(?=.*[A-Z]).+$", ErrorMessage = "Password must contain at least one uppercase letter.")]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Range(1, 2, ErrorMessage = "Role must be Admin (1) or Customer (2).")]
    public UserRole Role { get; set; }
}
