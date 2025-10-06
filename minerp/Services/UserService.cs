using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MiniERP.DTO;
using MiniERP.Infrastructure;
using MiniERP.Infrastructure.Options;
using MiniERP.Models;

namespace MiniERP.Services;

public sealed class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _um;
    private readonly SignInManager<ApplicationUser> _sm;
    private readonly JwtOptions _jwt;

    public UserService(UserManager<ApplicationUser> um, SignInManager<ApplicationUser> sm, IOptions<JwtOptions> jwt)
    {
        _um = um; _sm = sm; _jwt = jwt.Value;
    }

    public async Task<string> RegisterAsync(RegisterDto dto, CancellationToken ct)
    {
        var user = new ApplicationUser { UserName = dto.Email, Email = dto.Email, EmailConfirmed = false, IsActive = true };
        var result = await _um.CreateAsync(user, dto.Password);
        if (!result.Succeeded) throw new InvalidOperationException(string.Join(";", result.Errors.Select(e => e.Description)));

        // Assign default role
        await _um.AddToRoleAsync(user, Roles.User);

        // Send confirmation token out-of-band via your email provider
        return await _um.GenerateEmailConfirmationTokenAsync(user);
    }

    public async Task<string> LoginAsync(LoginDto dto, CancellationToken ct)
    {
        var user = await _um.FindByEmailAsync(dto.Email) ?? throw new UnauthorizedAccessException("Invalid credentials");

        if (!user.IsActive) throw new UnauthorizedAccessException("Account disabled");
        if (!user.EmailConfirmed) throw new UnauthorizedAccessException("Email not confirmed");

        var result = await _sm.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);
        if (!result.Succeeded) throw new UnauthorizedAccessException("Invalid credentials");

        // If user has 2FA enabled, validate code (in real app, split flow)
        if (await _um.GetTwoFactorEnabledAsync(user))
        {
            if (string.IsNullOrEmpty(dto.TwoFactorCode)) throw new UnauthorizedAccessException("2FA required");
            var twoFa = await _sm.TwoFactorSignInAsync("Email", dto.TwoFactorCode, false, false);
            if (!twoFa.Succeeded) throw new UnauthorizedAccessException("Invalid 2FA code");
        }

        return GenerateJwt(user);
    }

    private string GenerateJwt(ApplicationUser user)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new("email", user.Email ?? ""),
            new("email_confirmed", user.EmailConfirmed ? "true" : "false"),
            new("is_active", user.IsActive ? "true" : "false")
        };

        var roles = _um.GetRolesAsync(user).GetAwaiter().GetResult();
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        // If 2FA used, add amr=mfa claim (example; normally from sign-in context)
        claims.Add(new Claim("amr", "mfa"));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SigningKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(_jwt.AccessTokenMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
