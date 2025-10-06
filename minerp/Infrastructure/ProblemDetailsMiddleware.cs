using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace MiniERP.Infrastructure;

public sealed class ProblemDetailsMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ProblemDetailsMiddleware> _logger;

    public ProblemDetailsMiddleware(RequestDelegate next, ILogger<ProblemDetailsMiddleware> logger)
    {
        _next = next; _logger = logger;
    }

    public async Task Invoke(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            await WriteProblem(ctx, HttpStatusCode.Conflict, "Concurrency conflict", ex);
        }
        catch (DbUpdateException ex)
        {
            await WriteProblem(ctx, HttpStatusCode.BadRequest, "Database update failed", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            await WriteProblem(ctx, HttpStatusCode.Forbidden, "Forbidden", ex);
        }
        catch (Exception ex)
        {
            await WriteProblem(ctx, HttpStatusCode.InternalServerError, "Server error", ex);
        }
    }

    private async Task WriteProblem(HttpContext ctx, HttpStatusCode code, string title, Exception ex)
    {
        var problem = new
        {
            type = "about:blank",
            title,
            status = (int)code,
            traceId = ctx.TraceIdentifier
        };

        _logger.LogError(ex, "{Title} {Status} {TraceId}", title, (int)code, ctx.TraceIdentifier);

        ctx.Response.ContentType = "application/problem+json";
        ctx.Response.StatusCode = (int)code;
        await ctx.Response.WriteAsync(JsonSerializer.Serialize(problem));
    }
}
