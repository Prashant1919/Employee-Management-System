using EMS.Domain.Common;
using EMS.Domain.Enums;

namespace EMS.Domain.Entities;

public class LeaveBalance : BaseEntity
{
    public int EmployeeId { get; set; }
    public LeaveType LeaveType { get; set; }
    public int Year { get; set; }
    public int TotalAllotted { get; set; }
    public int Used { get; set; } = 0;

    // Not stored in DB - calculated
    public int Remaining => TotalAllotted - Used;

    // Navigation
    public Employee Employee { get; set; } = null!;
}
