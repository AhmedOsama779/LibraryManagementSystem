using System.Security.Claims;
using LibraryManagementSystem.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    protected Guid CurrentUserId =>
        Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : Guid.Empty;

    protected ActionResult<ApiResponse<T>> Ok200<T>(T data, string? message = null) =>
        Ok(ApiResponse<T>.Ok(data, message));
}