using MiniERP.Dtos;

namespace MiniERP.Services;

public interface IAttendanceService
{
    Task<int> GetEmployeesPresentTodayCountAsync();

    Task<AttendanceResponseDto> ClockInAsync(int employeeId, string userId);
    Task<AttendanceResponseDto> ClockOutAsync(int employeeId, string userId);
    Task<AttendanceResponseDto> ManualAdjustAsync(ManualAdjustDto dto, string userId);

    Task<IEnumerable<AttendanceResponseDto>> GetForEmployeeAsync(int employeeId, DateOnly? from = null, DateOnly? to = null);
    Task<IEnumerable<AttendanceResponseDto>> GetReportAsync(DateOnly from, DateOnly to);
}
