using System.ComponentModel.DataAnnotations;
using MiniERP.Infrastructure;

namespace MiniERP.DTO;

public sealed class RegisterDto
{
    [Required, EmailAddress] public string Email { get; init; } = default!;
    [Required, StringLength(100, MinimumLength = 12)]
    [Sensitive] public string Password { get; init; } = default!;
    [Required] public string FullName { get; init; } = default!;
}

public sealed class LoginDto
{
    [Required, EmailAddress] public string Email { get; init; } = default!;
    [Required, StringLength(100, MinimumLength = 12)]
    [Sensitive] public string Password { get; init; } = default!;
    public string? TwoFactorCode { get; init; } // if 2FA
}
