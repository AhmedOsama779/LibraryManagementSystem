using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Application.DTOs.Users;
using LibraryManagementSystem.Application.Exceptions;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace LibraryManagementSystem.Infrastructure.Identity;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserService(UserManager<ApplicationUser> userManager) => _userManager = userManager;

    public async Task<SystemUserDto> CreateUserAsync(CreateSystemUserDto dto)
    {
        if (!AppRoles.All.Contains(dto.Role))
            throw new BadRequestException($"Role must be one of: {string.Join(", ", AppRoles.All)}.");

        if (await _userManager.FindByEmailAsync(dto.Email) is not null)
            throw new BadRequestException($"A user with email '{dto.Email}' already exists.");

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            IsActive = true,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            throw new BadRequestException(string.Join(" ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, dto.Role);
        return ToDto(user, dto.Role);
    }

    public async Task<IReadOnlyList<SystemUserDto>> GetAllAsync()
    {
        var users = _userManager.Users.ToList();
        var result = new List<SystemUserDto>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add(ToDto(user, roles.FirstOrDefault() ?? "Unassigned"));
        }
        return result;
    }

    public async Task<SystemUserDto> GetByIdAsync(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString()) ?? throw new NotFoundException("User", id);
        var roles = await _userManager.GetRolesAsync(user);
        return ToDto(user, roles.FirstOrDefault() ?? "Unassigned");
    }

    public async Task<SystemUserDto> UpdateAsync(Guid id, UpdateSystemUserDto dto)
    {
        var user = await _userManager.FindByIdAsync(id.ToString()) ?? throw new NotFoundException("User", id);
        if (!AppRoles.All.Contains(dto.Role))
            throw new BadRequestException($"Role must be one of: {string.Join(", ", AppRoles.All)}.");

        user.FullName = dto.FullName;
        user.IsActive = dto.IsActive;
        await _userManager.UpdateAsync(user);

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (!currentRoles.Contains(dto.Role))
        {
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, dto.Role);
        }
        return ToDto(user, dto.Role);
    }

    public async Task DeactivateAsync(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString()) ?? throw new NotFoundException("User", id);
        user.IsActive = false;
        await _userManager.UpdateAsync(user);
    }

    private static SystemUserDto ToDto(ApplicationUser user, string role) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email!,
        IsActive = user.IsActive,
        Role = role,
        CreatedAt = user.CreatedAt,
        LastLoginAt = user.LastLoginAt
    };
}