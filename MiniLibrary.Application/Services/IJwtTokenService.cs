using MiniLibrary.Domain;

namespace MiniLibrary.Application.Services;

public interface IJwtTokenService
{
    string GenerateToken(int userId, string email, UserRole role);
}
