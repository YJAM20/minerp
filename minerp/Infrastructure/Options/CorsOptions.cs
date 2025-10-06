using System.ComponentModel.DataAnnotations;

namespace MiniERP.Infrastructure.Options;

public sealed class CorsOptions
{
    [Required] public List<string> AllowedOrigins { get; init; } = new();
}
