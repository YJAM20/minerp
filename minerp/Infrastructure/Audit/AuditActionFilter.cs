using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using MiniERP.Data;
using MiniERP.Infrastructure.Options;
using MiniERP.Models;
using System;

namespace MiniERP.Infrastructure.Audit;

public sealed class AuditActionFilter : IAsyncActionFilter
{
    private readonly AuditOptions _options;
    private readonly AppDbContext _db;
    private readonly ILogger<AuditActionFilter> _logger;

    public AuditActionFilter(IOptions<AuditOptions> options, AppDbContext db, ILogger<AuditActionFilter> logger)
    {
        _options = options.Value; _db = db; _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!_options.Enabled)
        {
            await next(); return;
        }

        var descriptor = (ControllerActionDescriptor)context.ActionDescriptor;

        var userId = context.HttpContext.User?.Identity?.IsAuthenticated == true
            ? context.HttpContext.User.FindFirst("sub")?.Value
            : null;

        var route = $"{descriptor.ControllerName}/{descriptor.ActionName}";
        var ip = context.HttpContext.Connection.RemoteIpAddress?.ToString();

        var argsSummary = new Dictionary<string, string?>();
        foreach (var kv in context.ActionArguments)
        {
            if (_options.AllowedArgumentKeys.Contains(kv.Key))
            {
                argsSummary[kv.Key] = SafeValue(kv.Value);
            }
            else
            {
                argsSummary[kv.Key] = "(redacted)";
            }
        }

        var started = DateTimeOffset.UtcNow;
        var executedContext = await next();
        var finished = DateTimeOffset.UtcNow;
        var success = executedContext.Exception == null;

        var audit = new AuditLog
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Route = route,
            IpAddress = ip,
            Success = success,
            StartedAt = started,
            FinishedAt = finished,
            Arguments = System.Text.Json.JsonSerializer.Serialize(argsSummary),
            StatusCode = executedContext.HttpContext.Response?.StatusCode
        };

        try
        {
            _db.AuditLogs.Add(audit);
            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to persist audit log for {Route}", route);
        }
    }

    private static string? SafeValue(object? value)
    {
        if (value is null) return null;
        var t = value.GetType();
        if (t.GetProperties().Any(p => Attribute.IsDefined(p, typeof(SensitiveAttribute)))) return "(redacted)";
        var s = value.ToString();
        if (string.IsNullOrWhiteSpace(s)) return s;
        if (s.Length > 256) return s.Substring(0, 256) + "…";
        return s;
    }
}
