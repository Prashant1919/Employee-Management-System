using EMS.Domain.Common;
using EMS.Domain.Enums;

namespace EMS.Domain.Entities;

public class Attendance : BaseEntity
{
    public int EmployeeId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly? CheckIn { get; set; }
    public TimeOnly? CheckOut { get; set; }
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
    public double? WorkingHours { get; set; }  // Auto-calculated on checkout
    public string? Remarks { get; set; }

    // Navigation
    public Employee Employee { get; set; } = null!;
}
