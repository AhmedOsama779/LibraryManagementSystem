using LibraryManagementSystem.API.Filters;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Users;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers;

[Authorize(Roles = AppRoles.Administrator)]
public class UsersController : ApiControllerBase
{
    private readonly IUserService _userService;
    public UsersController(IUserService userService) => _userService = userService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SystemUserDto>>>> GetAll() =>
        Ok200(await _userService.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<SystemUserDto>>> GetById(Guid id) =>
        Ok200(await _userService.GetByIdAsync(id));

    [HttpPost, LogActivity("CREATE", "User")]
    public async Task<ActionResult<ApiResponse<SystemUserDto>>> Create(CreateSystemUserDto dto)
    {
        var user = await _userService.CreateUserAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, ApiResponse<SystemUserDto>.Ok(user, "User created."));
    }

    [HttpPut("{id:guid}"), LogActivity("UPDATE", "User")]
    public async Task<ActionResult<ApiResponse<SystemUserDto>>> Update(Guid id, UpdateSystemUserDto dto) =>
        Ok200(await _userService.UpdateAsync(id, dto), "User updated.");

    [HttpDelete("{id:guid}"), LogActivity("DEACTIVATE", "User")]
    public async Task<ActionResult<ApiResponse<object>>> Deactivate(Guid id)
    {
        await _userService.DeactivateAsync(id);
        return Ok200<object>(new { }, "User deactivated.");
    }
}