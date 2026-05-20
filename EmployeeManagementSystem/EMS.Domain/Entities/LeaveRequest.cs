using EMS.Domain.Common;
using EMS.Domain.Enums;

namespace EMS.Domain.Entities;

public class LeaveRequest : BaseEntity
{
    public int EmployeeId { get; set; }
    public LeaveType LeaveType { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public int TotalDays { get; set; }
    public string Reason { get; set; } = string.Empty;
    public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
    public string? RejectionReason { get; set; }

    // Who approved/rejected
    public int? ApprovedById { get; set; }
    public DateTime? ApprovedAt { get; set; }

    // Navigation
    public Employee Employee { get; set; } = null!;
    public User? ApprovedBy { get; set; }
}
