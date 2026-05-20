using EMS.Application.DTOs.Common;
using EMS.Application.DTOs.Department;
using EMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers;

[ApiController]
[Route("api/departments")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentsController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    /// <summary>Get all departments</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<DepartmentResponseDto>>>> GetAll()
    {
        var result = await _departmentService.GetAllAsync();
        return Ok(ApiResponse<List<DepartmentResponseDto>>.Ok(result));
    }

    /// <summary>Get department by ID</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<DepartmentResponseDto>>> GetById(int id)
    {
        var result = await _departmentService.GetByIdAsync(id);
        return Ok(ApiResponse<DepartmentResponseDto>.Ok(result));
    }

    /// <summary>Get active departments as dropdown for Angular forms</summary>
    [HttpGet("dropdown")]
    public async Task<ActionResult<ApiResponse<List<DropdownDto>>>> GetDropdown()
    {
        var result = await _departmentService.GetDropdownAsync();
        return Ok(ApiResponse<List<DropdownDto>>.Ok(result));
    }

    /// <summary>Create a new department (Admin only)</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<DepartmentResponseDto>>> Create([FromBody] CreateDepartmentDto dto)
    {
        var result = await _departmentService.CreateAsync(dto);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<DepartmentResponseDto>.Ok(result, "Department created successfully."));
    }

    /// <summary>Update department (Admin only)</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<DepartmentResponseDto>>> Update(
        int id, [FromBody] UpdateDepartmentDto dto)
    {
        var result = await _departmentService.UpdateAsync(id, dto);
        return Ok(ApiResponse<DepartmentResponseDto>.Ok(result, "Department updated successfully."));
    }

    /// <summary>Delete department (Admin only)</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
    {
        await _departmentService.DeleteAsync(id);
        return Ok(ApiResponse<string>.Ok("Department deleted successfully."));
    }
}
