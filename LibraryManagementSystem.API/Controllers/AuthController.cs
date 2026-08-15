using LibraryManagementSystem.API.Filters;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Auth;
using LibraryManagementSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LibraryManagementSystem.API.Controllers;

public class AuthController : ApiControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("login")]
    [EnableRateLimiting("LoginPolicy")]
    [LogActivity("LOGIN", "User")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request, HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok200(result, "Login successful.");
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Refresh(RefreshTokenRequestDto request)
    {
        var result = await _authService.RefreshTokenAsync(request, HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok200(result, "Token refreshed.");
    }

    [HttpPost("revoke"), Authorize]
    public async Task<ActionResult<ApiResponse<object>>> Revoke(RefreshTokenRequestDto request)
    {
        await _authService.RevokeTokenAsync(request.RefreshToken);
        return Ok200<object>(new { }, "Token revoked.");
    }

    [HttpPost("change-password"), Authorize]
    public async Task<ActionResult<ApiResponse<object>>> ChangePassword(ChangePasswordDto request)
    {
        await _authService.ChangePasswordAsync(CurrentUserId, request);
        return Ok200<object>(new { }, "Password changed.");
    }
}