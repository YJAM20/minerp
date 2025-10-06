using System.ComponentModel.DataAnnotations;

namespace MiniERP.Infrastructure.Options;

public sealed class JwtOptions
{
    [Required] public string Issuer { get; init; } = default!;
    [Required] public string Audience { get; init; } = default!;
    [Required, MinLength(32)] public string SigningKey { get; init; } = default!;
    public int AccessTokenMinutes { get; init; } = 60;
}
