using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Application.DTOs.Auth;

namespace LibraryManagementSystem.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request, string? ipAddress);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request, string? ipAddress);
    Task RevokeTokenAsync(string refreshToken);
    Task ChangePasswordAsync(Guid userId, ChangePasswordDto request);
}
