using EMS.Application.DTOs.Common;
using EMS.Application.DTOs.Designation;
using EMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers;

[ApiController]
[Route("api/designations")]
[Authorize]
public class DesignationsController : ControllerBase
{
    private readonly IDesignationService _designationService;

    public DesignationsController(IDesignationService designationService)
    {
        _designationService = designationService;
    }

    /// <summary>Get all designations - optional filter by departmentId</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<DesignationResponseDto>>>> GetAll(
        [FromQuery] int? departmentId)
    {
        var result = await _designationService.GetAllAsync(departmentId);
        return Ok(ApiResponse<List<DesignationResponseDto>>.Ok(result));
    }

    /// <summary>Get designation by ID</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<DesignationResponseDto>>> GetById(int id)
    {
        var result = await _designationService.GetByIdAsync(id);
        return Ok(ApiResponse<DesignationResponseDto>.Ok(result));
    }

    /// <summary>Get designations dropdown - optional filter by departmentId for Angular cascading selects</summary>
    [HttpGet("dropdown")]
    public async Task<ActionResult<ApiResponse<List<DropdownDto>>>> GetDropdown(
        [FromQuery] int? departmentId)
    {
        var result = await _designationService.GetDropdownAsync(departmentId);
        return Ok(ApiResponse<List<DropdownDto>>.Ok(result));
    }

    /// <summary>Create designation (Admin only)</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<DesignationResponseDto>>> Create(
        [FromBody] CreateDesignationDto dto)
    {
        var result = await _designationService.CreateAsync(dto);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<DesignationResponseDto>.Ok(result, "Designation created successfully."));
    }

    /// <summary>Update designation (Admin only)</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<DesignationResponseDto>>> Update(
        int id, [FromBody] UpdateDesignationDto dto)
    {
        var result = await _designationService.UpdateAsync(id, dto);
        return Ok(ApiResponse<DesignationResponseDto>.Ok(result, "Designation updated successfully."));
    }

    /// <summary>Delete designation (Admin only)</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
    {
        await _designationService.DeleteAsync(id);
        return Ok(ApiResponse<string>.Ok("Designation deleted successfully."));
    }
}
