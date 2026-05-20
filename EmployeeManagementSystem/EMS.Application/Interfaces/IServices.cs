using EMS.Application.DTOs.Auth;
using EMS.Application.DTOs.Attendance;
using EMS.Application.DTOs.Common;
using EMS.Application.DTOs.Department;
using EMS.Application.DTOs.Designation;
using EMS.Application.DTOs.Employee;
using EMS.Application.DTOs.Leave;
using EMS.Application.DTOs.Payroll;

namespace EMS.Application.Interfaces;

public interface IAuthService
{
    Task<TokenResponseDto> LoginAsync(LoginDto dto);
    Task<TokenResponseDto> RegisterAsync(RegisterDto dto);
    Task<TokenResponseDto> RefreshTokenAsync(RefreshTokenDto dto);
    Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
    Task LogoutAsync(int userId);
}

public interface IEmployeeService
{
    Task<EmployeeResponseDto> GetByIdAsync(int id);
    Task<PagedResponse<EmployeeResponseDto>> GetAllAsync(EmployeeFilterDto filter);
    Task<List<DropdownDto>> GetDropdownAsync();
    Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto);
    Task<EmployeeResponseDto> UpdateAsync(int id, UpdateEmployeeDto dto);
    Task DeleteAsync(int id);
    Task<bool> ToggleStatusAsync(int id);
}

public interface IDepartmentService
{
    Task<List<DepartmentResponseDto>> GetAllAsync();
    Task<DepartmentResponseDto> GetByIdAsync(int id);
    Task<List<DropdownDto>> GetDropdownAsync();
    Task<DepartmentResponseDto> CreateAsync(CreateDepartmentDto dto);
    Task<DepartmentResponseDto> UpdateAsync(int id, UpdateDepartmentDto dto);
    Task DeleteAsync(int id);
}

public interface IDesignationService
{
    Task<List<DesignationResponseDto>> GetAllAsync(int? departmentId = null);
    Task<DesignationResponseDto> GetByIdAsync(int id);
    Task<List<DropdownDto>> GetDropdownAsync(int? departmentId = null);
    Task<DesignationResponseDto> CreateAsync(CreateDesignationDto dto);
    Task<DesignationResponseDto> UpdateAsync(int id, UpdateDesignationDto dto);
    Task DeleteAsync(int id);
}

public interface IAttendanceService
{
    Task<AttendanceResponseDto> CheckInAsync(CheckInDto dto);
    Task<AttendanceResponseDto> CheckOutAsync(CheckOutDto dto);
    Task<AttendanceResponseDto?> GetTodayAsync(int employeeId);
    Task<PagedResponse<AttendanceResponseDto>> GetAllAsync(AttendanceFilterDto filter);
    Task BulkMarkAsync(BulkAttendanceDto dto);
}

public interface ILeaveService
{
    Task<LeaveResponseDto> ApplyAsync(ApplyLeaveDto dto);
    Task<LeaveResponseDto> ApproveOrRejectAsync(int leaveId, int approverUserId, ApproveRejectLeaveDto dto);
    Task<LeaveResponseDto> CancelAsync(int leaveId, int employeeId);
    Task<LeaveResponseDto> GetByIdAsync(int id);
    Task<PagedResponse<LeaveResponseDto>> GetAllAsync(LeaveFilterDto filter);
    Task<LeaveBalanceResponseDto> GetBalanceAsync(int employeeId, int year);
}

public interface IPayrollService
{
    Task<PayrollResponseDto> GenerateAsync(GeneratePayrollDto dto);
    Task<PayrollResponseDto> GetByIdAsync(int id);
    Task<PagedResponse<PayrollResponseDto>> GetAllAsync(PayrollFilterDto filter);
    Task<PayrollResponseDto> MarkAsPaidAsync(int payrollId);
}
