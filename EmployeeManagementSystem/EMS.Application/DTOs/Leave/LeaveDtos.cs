using EMS.Domain.Enums;

namespace EMS.Application.DTOs.Leave;

public class ApplyLeaveDto
{
    public int EmployeeId { get; set; }
    public LeaveType LeaveType { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class ApproveRejectLeaveDto
{
    public LeaveStatus Status { get; set; }       // Approved or Rejected
    public string? RejectionReason { get; set; }  // Required when Rejected
}

public class LeaveResponseDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string LeaveType { get; set; } = string.Empty;
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public int TotalDays { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }
    public string? ApprovedByEmail { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

// Leave balance per type for an employee - shown on Angular leave page
public class LeaveBalanceResponseDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int Year { get; set; }
    public List<LeaveBalanceItemDto> Balances { get; set; } = new();
}

public class LeaveBalanceItemDto
{
    public string LeaveType { get; set; } = string.Empty;
    public int TotalAllotted { get; set; }
    public int Used { get; set; }
    public int Remaining { get; set; }
}

// Filter params for Angular leave list page
public class LeaveFilterDto
{
    public int? EmployeeId { get; set; }
    public LeaveStatus? Status { get; set; }
    public LeaveType? LeaveType { get; set; }
    public int? Year { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
