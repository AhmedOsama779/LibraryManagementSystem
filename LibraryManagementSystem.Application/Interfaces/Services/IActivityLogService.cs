using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.ActivityLogs;

namespace LibraryManagementSystem.Application.Interfaces.Services;
public interface IActivityLogService
{
    Task LogAsync(Guid? userId, string? userName, string action, string entityName, string? entityId, string? details, string? ipAddress);
    Task<PagedResult<ActivityLogDto>> GetPagedAsync(PaginationParams query);
}
