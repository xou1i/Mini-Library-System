using MiniLibrary.Application.DTOs.Auth;

namespace MiniLibrary.Application.Services;

public interface IAuthService
{
    Task<TokenResponseDto?> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);
    Task<TokenResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}
