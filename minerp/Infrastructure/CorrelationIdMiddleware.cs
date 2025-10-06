using System.Diagnostics;

namespace MiniERP.Infrastructure;

public sealed class CorrelationIdMiddleware
{
    public const string HeaderName = "X-Correlation-ID";
    private readonly RequestDelegate _next;
    public CorrelationIdMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context)
    {
        var cid = context.Request.Headers.TryGetValue(HeaderName, out var values) && !string.IsNullOrWhiteSpace(values)
            ? values.ToString()
            : Guid.NewGuid().ToString("n");

        context.Response.Headers[HeaderName] = cid;

        using var activity = new Activity("HTTP " + context.Request.Method);
        activity.AddTag("correlation_id", cid);
        activity.Start();

        using (context.RequestServices.GetRequiredService<ILogger<CorrelationIdMiddleware>>()
                   .BeginScope(new Dictionary<string, object> { ["CorrelationId"] = cid }))
        {
            await _next(context);
        }

        activity.Stop();
    }
}
