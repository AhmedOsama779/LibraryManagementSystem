using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.ActivityLogs;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Infrastructure.Services;

public class ActivityLogService : IActivityLogService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public ActivityLogService(AppDbContext context, IMapper mapper) { _context = context; _mapper = mapper; }

    public async Task LogAsync(Guid? userId, string? userName, string action, string entityName, string? entityId, string? details, string? ipAddress)
    {
        _context.ActivityLogs.Add(new ActivityLog
        {
            UserId = userId,
            UserName = userName,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Details = details,
            IpAddress = ipAddress,
            Timestamp = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
    }

    public async Task<PagedResult<ActivityLogDto>> GetPagedAsync(PaginationParams query)
    {
        var logs = _context.ActivityLogs.OrderByDescending(l => l.Timestamp).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            logs = logs.Where(l => (l.UserName ?? "").ToLower().Contains(term)
                || l.EntityName.ToLower().Contains(term) || l.Action.ToLower().Contains(term));
        }

        var totalCount = await logs.CountAsync();
        var items = await logs.Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).ToListAsync();

        return new PagedResult<ActivityLogDto>
        {
            Items = _mapper.Map<List<ActivityLogDto>>(items),
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }
}