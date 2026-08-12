using AssetMS.Application.Features.Auth.Commands;
using AssetMS.Application.Features.Auth.DTOs;
using AssetMS.Application.Interfaces;
using AssetMS.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AssetMS.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly LoginCommand _loginCommand;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICurrentUserService _currentUser;

    public AuthController(
        LoginCommand loginCommand,
        UserManager<ApplicationUser> userManager,
        ICurrentUserService currentUser)
    {
        _loginCommand = loginCommand;
        _userManager = userManager;
        _currentUser = currentUser;
    }

    /// <summary>Authenticate and receive a JWT token</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var result = await _loginCommand.ExecuteAsync(request, ct);
        return Ok(result);
    }

    /// <summary>Get current authenticated user info</summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<CurrentUserDto>> Me(CancellationToken ct)
    {
        var user = await _userManager.FindByIdAsync(_currentUser.UserId!.Value.ToString());
        if (user == null) return NotFound();

        var roles = await _userManager.GetRolesAsync(user);

        return Ok(new CurrentUserDto
        {
            Id = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = roles.ToList(),
            IsActive = user.IsActive
        });
    }

    /// <summary>Logout - client should discard the token</summary>
    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
    {
        // JWT is stateless. Client discards the token.
        // For enhanced security, a token blacklist can be implemented later.
        return Ok(new { message = "Logged out successfully." });
    }
}
