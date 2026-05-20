using EMS.Application.DTOs.Common;
using EMS.Application.DTOs.Employee;
using EMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers;

[ApiController]
[Route("api/employees")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    /// <summary>Get paginated employee list with optional filters</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<EmployeeResponseDto>>>> GetAll(
        [FromQuery] EmployeeFilterDto filter)
    {
        var result = await _employeeService.GetAllAsync(filter);
        return Ok(ApiResponse<PagedResponse<EmployeeResponseDto>>.Ok(result));
    }

    /// <summary>Get employee by ID</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<EmployeeResponseDto>>> GetById(int id)
    {
        var result = await _employeeService.GetByIdAsync(id);
        return Ok(ApiResponse<EmployeeResponseDto>.Ok(result));
    }

    /// <summary>Get all active employees as dropdown list for Angular forms</summary>
    [HttpGet("dropdown")]
    public async Task<ActionResult<ApiResponse<List<DropdownDto>>>> GetDropdown()
    {
        var result = await _employeeService.GetDropdownAsync();
        return Ok(ApiResponse<List<DropdownDto>>.Ok(result));
    }

    /// <summary>Create a new employee (Admin, HR only)</summary>
    [HttpPost]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<EmployeeResponseDto>>> Create([FromBody] CreateEmployeeDto dto)
    {
        var result = await _employeeService.CreateAsync(dto);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<EmployeeResponseDto>.Ok(result, "Employee created successfully."));
    }

    /// <summary>Update employee details (Admin, HR only)</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<EmployeeResponseDto>>> Update(
        int id, [FromBody] UpdateEmployeeDto dto)
    {
        var result = await _employeeService.UpdateAsync(id, dto);
        return Ok(ApiResponse<EmployeeResponseDto>.Ok(result, "Employee updated successfully."));
    }

    /// <summary>Soft delete employee (Admin only)</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
    {
        await _employeeService.DeleteAsync(id);
        return Ok(ApiResponse<string>.Ok("Employee deleted successfully."));
    }

    /// <summary>Toggle employee active/inactive status</summary>
    [HttpPatch("{id:int}/toggle-status")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<string>>> ToggleStatus(int id)
    {
        var isActive = await _employeeService.ToggleStatusAsync(id);
        var message = isActive ? "Employee activated successfully." : "Employee deactivated successfully.";
        return Ok(ApiResponse<string>.Ok(message));
    }
}
