using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.ActivityLogs;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers;

[Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}")]
public class ActivityLogsController : ApiControllerBase
{
    private readonly IActivityLogService _activityLogService;
    public ActivityLogsController(IActivityLogService activityLogService) => _activityLogService = activityLogService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ActivityLogDto>>>> GetPaged([FromQuery] PaginationParams query) =>
        Ok200(await _activityLogService.GetPagedAsync(query));
}