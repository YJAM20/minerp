namespace MiniERP.Models;

public sealed class AuditLog
{
    public Guid Id { get; set; }
    public string? UserId { get; set; }
    public string Route { get; set; } = default!;
    public string? IpAddress { get; set; }
    public bool Success { get; set; }
    public int? StatusCode { get; set; }
    public string? Arguments { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset FinishedAt { get; set; }
}
