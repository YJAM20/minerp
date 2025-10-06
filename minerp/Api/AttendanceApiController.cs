using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Dtos;
using MiniERP.Services;
using System.Security.Claims;

namespace MiniERP.Api;

[Route("api/[controller]")]
[ApiController]
[Authorize] // fallback policy protects everything here
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _svc;

    public AttendanceController(IAttendanceService svc) => _svc = svc;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Employees can only manage their own
    private bool IsSelf(int employeeId) =>
        int.TryParse(User.FindFirstValue("employee_id"), out var eid) && eid == employeeId;

    [HttpPost("clockin")]
    public async Task<IActionResult> ClockIn([FromBody] ClockInDto dto)
    {
        if (!IsSelf(dto.EmployeeId) && !User.IsInRole("HR") && !User.IsInRole("Admin")) return Forbid();
        var res = await _svc.ClockInAsync(dto.EmployeeId, UserId);
        return Ok(res);
    }

    [HttpPost("clockout")]
    public async Task<IActionResult> ClockOut([FromBody] ClockOutDto dto)
    {
        if (!IsSelf(dto.EmployeeId) && !User.IsInRole("HR") && !User.IsInRole("Admin")) return Forbid();
        var res = await _svc.ClockOutAsync(dto.EmployeeId, UserId);
        return Ok(res);
    }

    [HttpPost("manual-adjust")]
    [Authorize(Policy = "HRorAdmin")]
    public async Task<IActionResult> ManualAdjust([FromBody] ManualAdjustDto dto)
    {
        var res = await _svc.ManualAdjustAsync(dto, UserId);
        return Ok(res);
    }

    [HttpGet("{employeeId:int}")]
    public async Task<IActionResult> GetForEmployee(int employeeId, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
    {
        // Self can view self; HR/Admin can view all
        if (!IsSelf(employeeId) && !User.IsInRole("HR") && !User.IsInRole("Admin")) return Forbid();
        var res = await _svc.GetForEmployeeAsync(employeeId, from, to);
        return Ok(res);
    }

    [HttpGet("/api/reports/attendance")]
    [Authorize(Policy = "ManagerOrAdmin")]
    public async Task<IActionResult> Report([FromQuery] DateOnly from, [FromQuery] DateOnly to)
    {
        var res = await _svc.GetReportAsync(from, to);
        return Ok(res);
    }
}
