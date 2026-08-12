using AssetMS.Application.Features.Auth.DTOs;
using AssetMS.Application.Interfaces;
using AssetMS.Domain.Entities;
using AssetMS.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace AssetMS.Application.Features.Auth.Commands;

public class LoginCommand
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtService _jwtService;
    private readonly IAuditService _auditService;

    public LoginCommand(
        UserManager<ApplicationUser> userManager,
        IJwtService jwtService,
        IAuditService auditService)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _auditService = auditService;
    }

    public async Task<LoginResponse> ExecuteAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null || !user.IsActive)
        {
            await _auditService.LogAsync(AuditAction.LoginFailure, "User", request.Email,
                notes: "User not found or inactive", cancellationToken: cancellationToken);
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var validPassword = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!validPassword)
        {
            await _auditService.LogAsync(AuditAction.LoginFailure, "User", user.Id.ToString(),
                notes: "Invalid password", cancellationToken: cancellationToken);
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var token = _jwtService.GenerateToken(user, roles);

        await _auditService.LogAsync(AuditAction.LoginSuccess, "User", user.Id.ToString(),
            cancellationToken: cancellationToken);

        return new LoginResponse
        {
            Token = token,
            Email = user.Email!,
            FullName = user.FullName,
            Roles = roles.ToList(),
            ExpiresAt = DateTime.UtcNow.AddHours(8)
        };
    }
}
