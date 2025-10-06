using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Data;
using MiniERP.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace MiniERP.Api;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "AdminOnly")]
public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db; _userManager = userManager;
    }

    public record ApproveDto([Required] int RequestId, [Required] string Password);

    [HttpPost("approve-user")]
    public async Task<IActionResult> Approve([FromBody] ApproveDto dto)
    {
        var req = await _db.RegisterRequests.FindAsync(dto.RequestId);
        if (req is null || req.Approved) return NotFound();

        var existing = await _userManager.FindByEmailAsync(req.Email);
        if (existing is null)
        {
            existing = new ApplicationUser
            {
                Email = req.Email,
                UserName = req.Email,
                FirstName = req.FirstName,
                LastName = req.LastName,
                EmailConfirmed = true,
                IsActive = true
            };
            var result = await _userManager.CreateAsync(existing, dto.Password);
            if (!result.Succeeded) return BadRequest(result.Errors);
        }
        else
        {
            existing.IsActive = true;
            await _userManager.UpdateAsync(existing);
        }

        if (!await _userManager.IsInRoleAsync(existing, req.DesiredRole))
            await _userManager.AddToRoleAsync(existing, req.DesiredRole);

        req.Approved = true;
        req.ApprovedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        req.ApprovedUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok();
    }
}
