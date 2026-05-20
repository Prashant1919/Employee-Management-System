namespace EMS.Application.DTOs.Payroll;

public class GeneratePayrollDto
{
    public int EmployeeId { get; set; }
    public int Month { get; set; }   // 1-12
    public int Year { get; set; }
    public decimal? OverrideBasicSalary { get; set; }  // Optional override
    public decimal OtherAllowances { get; set; } = 0;
    public decimal OtherDeductions { get; set; } = 0;
    public string? Remarks { get; set; }
}

public class PayrollResponseDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string DesignationTitle { get; set; } = string.Empty;
    public int Month { get; set; }
    public int Year { get; set; }
    public string MonthName { get; set; } = string.Empty;  // "January", "February"

    // Earnings
    public decimal BasicSalary { get; set; }
    public decimal HRA { get; set; }
    public decimal TransportAllowance { get; set; }
    public decimal OtherAllowances { get; set; }
    public decimal GrossSalary { get; set; }

    // Deductions
    public decimal PFDeduction { get; set; }
    public decimal TaxDeduction { get; set; }
    public decimal OtherDeductions { get; set; }
    public decimal TotalDeductions { get; set; }

    // Final
    public decimal NetSalary { get; set; }

    // Attendance
    public int WorkingDays { get; set; }
    public int PresentDays { get; set; }
    public int LeaveDays { get; set; }

    public bool IsPaid { get; set; }
    public DateTime? PaidOn { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
}

// Filter params for Angular payroll list page
public class PayrollFilterDto
{
    public int? EmployeeId { get; set; }
    public int? Month { get; set; }
    public int? Year { get; set; }
    public bool? IsPaid { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
