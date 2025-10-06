using Microsoft.EntityFrameworkCore;
using MiniERP.Data;
using MiniERP.Dtos;
using MiniERP.Models;

namespace MiniERP.Services;

public class AttendanceService : IAttendanceService
{
    private readonly ApplicationDbContext _db;
    public AttendanceService(ApplicationDbContext db) => _db = db;

    public Task<int> GetEmployeesPresentTodayCountAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return _db.Attendances
            .Where(a => a.Date == today && a.InTime != null)
            .Select(a => a.EmployeeId)
            .Distinct()
            .CountAsync();
    }

    public async Task<AttendanceResponseDto> ClockInAsync(int employeeId, string userId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var now = TimeOnly.FromDateTime(DateTime.UtcNow);

        var rec = await _db.Attendances.FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date == today);
        if (rec == null)
        {
            rec = new Attendance
            {
                EmployeeId = employeeId,
                Date = today,
                InTime = now,
                Status = AttendanceStatus.Present,
                CreatedBy = userId
            };
            _db.Attendances.Add(rec);
        }
        else if (rec.InTime == null)
        {
            rec.InTime = now;
            rec.CreatedBy = userId;
        }
        else
        {
            // already clocked in
        }

        await _db.SaveChangesAsync();
        return ToDto(rec);
    }

    public async Task<AttendanceResponseDto> ClockOutAsync(int employeeId, string userId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var now = TimeOnly.FromDateTime(DateTime.UtcNow);

        var rec = await _db.Attendances.FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date == today)
                  ?? throw new InvalidOperationException("Not clocked in.");

        rec.OutTime = now;
        if (rec.InTime.HasValue && rec.OutTime.HasValue)
            rec.DurationMinutes = (int)(rec.OutTime.Value.ToTimeSpan() - rec.InTime.Value.ToTimeSpan()).TotalMinutes;

        rec.CreatedBy = userId;
        await _db.SaveChangesAsync();
        return ToDto(rec);
    }

    public async Task<AttendanceResponseDto> ManualAdjustAsync(ManualAdjustDto dto, string userId)
    {
        var rec = await _db.Attendances.FirstOrDefaultAsync(a => a.EmployeeId == dto.EmployeeId && a.Date == dto.Date);
        if (rec is null)
        {
            rec = new Attendance { EmployeeId = dto.EmployeeId, Date = dto.Date };
            _db.Attendances.Add(rec);
        }

        rec.InTime = dto.InTime;
        rec.OutTime = dto.OutTime;
        rec.DurationMinutes = dto.DurationMinutes ?? (rec.InTime.HasValue && rec.OutTime.HasValue
            ? (int)(rec.OutTime.Value.ToTimeSpan() - rec.InTime.Value.ToTimeSpan()).TotalMinutes
            : null);
        rec.Status = dto.Status;
        rec.CreatedBy = userId;

        await _db.SaveChangesAsync();
        return ToDto(rec);
    }

    public async Task<IEnumerable<AttendanceResponseDto>> GetForEmployeeAsync(int employeeId, DateOnly? from = null, DateOnly? to = null)
    {
        var q = _db.Attendances.AsNoTracking().Where(a => a.EmployeeId == employeeId);
        if (from.HasValue) q = q.Where(a => a.Date >= from.Value);
        if (to.HasValue) q = q.Where(a => a.Date <= to.Value);

        var list = await q.OrderByDescending(a => a.Date).ToListAsync();
        return list.Select(ToDto);
    }

    public async Task<IEnumerable<AttendanceResponseDto>> GetReportAsync(DateOnly from, DateOnly to)
    {
        var list = await _db.Attendances.AsNoTracking()
            .Where(a => a.Date >= from && a.Date <= to)
            .OrderBy(a => a.EmployeeId).ThenBy(a => a.Date)
            .ToListAsync();
        return list.Select(ToDto);
    }

    private static AttendanceResponseDto ToDto(Attendance a) => new()
    {
        Id = a.Id,
        EmployeeId = a.EmployeeId,
        Date = a.Date,
        InTime = a.InTime,
        OutTime = a.OutTime,
        DurationMinutes = a.DurationMinutes,
        Status = a.Status
    };
}
