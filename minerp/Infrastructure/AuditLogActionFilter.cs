using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using MiniERP.Data;
using MiniERP.Models;

namespace MiniERP.Infrastructure
{
    /// <summary>
    /// يسجّل أي عمليات تعديل (Create/Update/Delete ..الخ) ويخزنها في جدول AuditLogs
    /// اربطه فقط على الأكشنات المعدّلة عبر [ServiceFilter(typeof(AuditLogActionFilter))]
    /// </summary>
    public class AuditLogActionFilter : IAsyncActionFilter
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<AuditLogActionFilter> _logger;

        public AuditLogActionFilter(ApplicationDbContext db, ILogger<AuditLogActionFilter> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // قبل التنفيذ: نقرأ البارامترات
            string argsJson = "{}";
            try
            {
                if (context.ActionArguments?.Count > 0)
                    argsJson = JsonSerializer.Serialize(context.ActionArguments);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to serialize ActionArguments.");
            }

            var userName = context.HttpContext.User?.Identity?.Name ?? "Anonymous";
            var path = context.HttpContext.Request?.Path.Value ?? "";
            var controller = context.RouteData.Values["controller"]?.ToString();
            var action = context.RouteData.Values["action"]?.ToString();

            // نفّذ الأكشن
            var executed = await next();

            var success = executed.Exception == null || executed.ExceptionHandled;
            var log = new AuditLog
            {
                Timestamp = DateTime.UtcNow,
                UserName = userName,
                Controller = controller,
                Action = action,
                Path = path,
                Arguments = argsJson,
                Succeeded = success,
                Error = success ? null : executed.Exception?.Message
            };

            try
            {
                _db.AuditLogs.Add(log);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to persist audit log.");
            }
        }
    }
}
