using Microsoft.EntityFrameworkCore;
using MiniLibrary.Application.DTOs.Auth;
using MiniLibrary.Application.Services;
using MiniLibrary.Domain;
using MiniLibrary.Infrastructure.Data;

namespace MiniLibrary.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;

    public AuthService(AppDbContext db, IPasswordHasher hasher, IJwtTokenService jwt)
    {
        _db = db;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<TokenResponseDto?> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
    {
        if (await _db.Users.AnyAsync(u => u.Email == request.Email, cancellationToken))
            return null;

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = _hasher.Hash(request.Password),
            Role = request.Role
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        var token = _jwt.GenerateToken(user.Id, user.Email, user.Role);
        return new TokenResponseDto { Token = token };
    }

    public async Task<TokenResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);
        if (user == null || !_hasher.Verify(request.Password, user.PasswordHash))
            return null;

        var token = _jwt.GenerateToken(user.Id, user.Email, user.Role);
        return new TokenResponseDto { Token = token };
    }
}
