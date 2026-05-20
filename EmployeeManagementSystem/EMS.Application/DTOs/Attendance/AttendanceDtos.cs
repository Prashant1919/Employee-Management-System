using EMS.Domain.Enums;

namespace EMS.Application.DTOs.Attendance;

public class CheckInDto
{
    public int EmployeeId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly CheckIn { get; set; }
}

public class CheckOutDto
{
    public int EmployeeId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly CheckOut { get; set; }
}

// For HR to mark attendance for multiple employees at once
public class BulkAttendanceDto
{
    public DateOnly Date { get; set; }
    public List<BulkAttendanceItemDto> Records { get; set; } = new();
}

public class BulkAttendanceItemDto
{
    public int EmployeeId { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Remarks { get; set; }
}

public class AttendanceResponseDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public TimeOnly? CheckIn { get; set; }
    public TimeOnly? CheckOut { get; set; }
    public string Status { get; set; } = string.Empty;
    public double? WorkingHours { get; set; }
    public string? Remarks { get; set; }
}

// Filter params for Angular attendance list page
public class AttendanceFilterDto
{
    public int? EmployeeId { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public AttendanceStatus? Status { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 30;
}
