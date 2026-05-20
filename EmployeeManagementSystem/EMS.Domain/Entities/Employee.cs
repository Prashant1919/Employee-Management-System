using EMS.Domain.Common;
using EMS.Domain.Enums;

namespace EMS.Domain.Entities;

public class Employee : BaseEntity
{
    public string EmployeeCode { get; set; } = string.Empty;  // Auto-generated: EMP0001
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public DateTime DateOfJoining { get; set; }
    public string? Address { get; set; }
    public Gender Gender { get; set; }
    public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;
    public decimal BasicSalary { get; set; }
    public bool IsActive { get; set; } = true;

    // Foreign Keys
    public int DepartmentId { get; set; }
    public int DesignationId { get; set; }

    // Navigation Properties
    public Department Department { get; set; } = null!;
    public Designation Designation { get; set; } = null!;
    public User? User { get; set; }
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    public ICollection<LeaveBalance> LeaveBalances { get; set; } = new List<LeaveBalance>();
    public ICollection<PayrollRecord> PayrollRecords { get; set; } = new List<PayrollRecord>();

    // Computed - not stored in DB
    public string FullName => $"{FirstName} {LastName}";
}
