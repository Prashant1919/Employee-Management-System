using EMS.Domain.Enums;

namespace EMS.Application.DTOs.Employee;

// Used when creating a new employee
public class CreateEmployeeDto
{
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
    public int DepartmentId { get; set; }
    public int DesignationId { get; set; }
}

// Used when updating an existing employee
public class UpdateEmployeeDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string? Address { get; set; }
    public Gender Gender { get; set; }
    public EmploymentType EmploymentType { get; set; }
    public decimal BasicSalary { get; set; }
    public int DepartmentId { get; set; }
    public int DesignationId { get; set; }
    public bool IsActive { get; set; }
}

// Returned to Angular - no sensitive fields
public class EmployeeResponseDto
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public DateTime DateOfJoining { get; set; }
    public string? Address { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string EmploymentType { get; set; } = string.Empty;
    public decimal BasicSalary { get; set; }
    public bool IsActive { get; set; }
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int DesignationId { get; set; }
    public string DesignationTitle { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

// Query params for filtering employee list - used by Angular list page
public class EmployeeFilterDto
{
    public string? Search { get; set; }           // Search by name, email, code
    public int? DepartmentId { get; set; }
    public int? DesignationId { get; set; }
    public bool? IsActive { get; set; }
    public string? EmploymentType { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
