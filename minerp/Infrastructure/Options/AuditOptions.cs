using System.ComponentModel.DataAnnotations;

namespace MiniERP.Infrastructure.Options;

public sealed class AuditOptions
{
    public bool Enabled { get; init; } = true;

    /// <summary>Log only these route/value pairs; otherwise log counts/placeholders.</summary>
    public List<string> AllowedArgumentKeys { get; init; } = new();

    /// <summary>Max body length (safe) if bodies enabled (not recommended)</summary>
    [Range(0, 1024)] public int MaxBodyLength { get; init; } = 0;
}
