using Microsoft.AspNetCore.Mvc;
using MiniLibrary.Application.DTOs.Auth;
using MiniLibrary.Application.DTOs.Common;
using MiniLibrary.Application.Services;

namespace MiniLibrary.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Register a new user and receive a JWT token.</summary>
    /// <param name="request">Name, email, password, role (Admin=1 or Customer=2).</param>
    /// <response code="200">Returns the JWT token.</response>
    /// <response code="400">Validation failed or email already exists.</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<TokenResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<TokenResponseDto>>> Register([FromBody] RegisterRequestDto request, CancellationToken cancellationToken)
    {
        if (request == null)
            return BadRequest(ApiResponse<TokenResponseDto>.Fail("Request body is required."));

        var result = await _authService.RegisterAsync(request, cancellationToken);
        if (result == null)
            return BadRequest(ApiResponse<TokenResponseDto>.Fail("Email is already registered."));

        return Ok(ApiResponse<TokenResponseDto>.Ok(result));
    }

    /// <summary>Login with email and password to receive a JWT token.</summary>
    /// <param name="request">Email and password.</param>
    /// <response code="200">Returns the JWT token.</response>
    /// <response code="401">Invalid email or password.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<TokenResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<TokenResponseDto>>> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
    {
        if (request == null)
            return BadRequest(ApiResponse<TokenResponseDto>.Fail("Request body is required."));

        var result = await _authService.LoginAsync(request, cancellationToken);
        if (result == null)
            return Unauthorized(ApiResponse<TokenResponseDto>.Fail("Invalid email or password."));

        return Ok(ApiResponse<TokenResponseDto>.Ok(result));
    }
}
