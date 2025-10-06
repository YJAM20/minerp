using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.DTO;
using MiniERP.Services;

namespace MiniERP.Controllers.Api.v1;

[ApiController]
[Route("api/v1/auth")]
[AllowAnonymous]
public sealed class AuthController : ControllerBase
{
    private readonly IUserService _users;
    public AuthController(IUserService users) => _users = users;

    [HttpPost("register")]
    public async Task<ActionResult> Register([FromBody] RegisterDto dto, CancellationToken ct)
    {
        var confirmationToken = await _users.RegisterAsync(dto, ct);
        // in real app, send via email provider. For dev, return token (dev-only).
        return Ok(new { message = "Confirmation email queued.", devEmailConfirmationToken = confirmationToken });
    }

    [HttpPost("login")]
    public async Task<ActionResult<object>> Login([FromBody] LoginDto dto, CancellationToken ct)
        => Ok(new { access_token = await _users.LoginAsync(dto, ct) });
}
