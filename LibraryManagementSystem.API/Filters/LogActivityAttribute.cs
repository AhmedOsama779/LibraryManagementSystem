using System.Security.Claims;
using LibraryManagementSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LibraryManagementSystem.API.Filters;

[AttributeUsage(AttributeTargets.Method)]
public class LogActivityAttribute : Attribute, IAsyncActionFilter
{
    private readonly string _action;
    private readonly string _entityName;
    public LogActivityAttribute(string action, string entityName) { _action = action; _entityName = entityName; }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executedContext = await next();

        if (executedContext.HttpContext.Response.StatusCode is < 200 or >= 300) return; 

        var logService = context.HttpContext.RequestServices.GetRequiredService<IActivityLogService>();
        var userIdClaim = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        Guid? userId = Guid.TryParse(userIdClaim, out var parsed) ? parsed : null;
        var userName = context.HttpContext.User.FindFirst(ClaimTypes.Name)?.Value;
        string? entityId = context.ActionArguments.TryGetValue("id", out var idVal) ? idVal?.ToString() : null;
        var ip = context.HttpContext.Connection.RemoteIpAddress?.ToString();

        await logService.LogAsync(userId, userName, _action, _entityName, entityId, null, ip);
    }
}