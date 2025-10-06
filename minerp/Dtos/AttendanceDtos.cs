using System.ComponentModel.DataAnnotations;
using MiniERP.Models;

namespace MiniERP.Dtos;

public record ClockInDto([Required] int EmployeeId);
public record ClockOutDto([Required] int EmployeeId);

public class ManualAdjustDto
{
    [Required] public int EmployeeId { get; set; }
    [Required] public DateOnly Date { get; set; }
    public TimeOnly? InTime { get; set; }
    public TimeOnly? OutTime { get; set; }
    [Range(0, 24 * 60)] public int? DurationMinutes { get; set; }
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Adjusted;
}

public class AttendanceResponseDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly? InTime { get; set; }
    public TimeOnly? OutTime { get; set; }
    public int? DurationMinutes { get; set; }
    public AttendanceStatus Status { get; set; }
}
