using EMS.Application.DTOs.Common;
using EMS.Application.DTOs.Payroll;
using EMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers;

[ApiController]
[Route("api/payroll")]
[Authorize]
public class PayrollController : ControllerBase
{
    private readonly IPayrollService _payrollService;

    public PayrollController(IPayrollService payrollService)
    {
        _payrollService = payrollService;
    }

    /// <summary>Get all payroll records with filters (Admin, HR only)</summary>
    [HttpGet]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<PagedResponse<PayrollResponseDto>>>> GetAll(
        [FromQuery] PayrollFilterDto filter)
    {
        var result = await _payrollService.GetAllAsync(filter);
        return Ok(ApiResponse<PagedResponse<PayrollResponseDto>>.Ok(result));
    }

    /// <summary>Get payroll record by ID</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<PayrollResponseDto>>> GetById(int id)
    {
        var result = await _payrollService.GetByIdAsync(id);
        return Ok(ApiResponse<PayrollResponseDto>.Ok(result));
    }

    /// <summary>Generate payroll for an employee for a specific month/year (Admin, HR only)</summary>
    [HttpPost("generate")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<PayrollResponseDto>>> Generate([FromBody] GeneratePayrollDto dto)
    {
        var result = await _payrollService.GenerateAsync(dto);
        return Ok(ApiResponse<PayrollResponseDto>.Ok(result, "Payroll generated successfully."));
    }

    /// <summary>Mark payroll as paid (Admin only)</summary>
    [HttpPatch("{id:int}/mark-paid")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<PayrollResponseDto>>> MarkAsPaid(int id)
    {
        var result = await _payrollService.MarkAsPaidAsync(id);
        return Ok(ApiResponse<PayrollResponseDto>.Ok(result, "Payroll marked as paid successfully."));
    }
}
