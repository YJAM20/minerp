using System.ComponentModel.DataAnnotations;

namespace MiniERP.Models;

public enum AttendanceStatus { Present = 0, Absent = 1, Adjusted = 2 }

public class Attendance
{
    public int Id { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    [Required]
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

    public TimeOnly? InTime { get; set; }
    public TimeOnly? OutTime { get; set; }

    public int? DurationMinutes { get; set; }

    [Required]
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;

    [StringLength(450)]
    public string? CreatedBy { get; set; } // user id who created/adjusted

    public virtual Employee Employee { get; set; } = null!;
}
