using EMS.Domain.Common;

namespace EMS.Domain.Entities;

public class PayrollRecord : BaseEntity
{
    public int EmployeeId { get; set; }
    public int Month { get; set; }    // 1-12
    public int Year { get; set; }

    // Earnings
    public decimal BasicSalary { get; set; }
    public decimal HRA { get; set; }              // 40% of basic
    public decimal TransportAllowance { get; set; }
    public decimal OtherAllowances { get; set; }
    public decimal GrossSalary { get; set; }

    // Deductions
    public decimal PFDeduction { get; set; }      // 12% of basic
    public decimal TaxDeduction { get; set; }
    public decimal OtherDeductions { get; set; }
    public decimal TotalDeductions { get; set; }

    // Final
    public decimal NetSalary { get; set; }

    // Attendance summary for this month
    public int WorkingDays { get; set; }
    public int PresentDays { get; set; }
    public int LeaveDays { get; set; }

    public bool IsPaid { get; set; } = false;
    public DateTime? PaidOn { get; set; }
    public string? Remarks { get; set; }

    // Navigation
    public Employee Employee { get; set; } = null!;
}
