using System.Security.Claims;
using EMS.Application.DTOs.Common;
using EMS.Application.DTOs.Leave;
using EMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers;

[ApiController]
[Route("api/leaves")]
[Authorize]
public class LeavesController : ControllerBase
{
    private readonly ILeaveService _leaveService;

    public LeavesController(ILeaveService leaveService)
    {
        _leaveService = leaveService;
    }

    /// <summary>Get all leave requests with filters and pagination</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<LeaveResponseDto>>>> GetAll(
        [FromQuery] LeaveFilterDto filter)
    {
        var result = await _leaveService.GetAllAsync(filter);
        return Ok(ApiResponse<PagedResponse<LeaveResponseDto>>.Ok(result));
    }

    /// <summary>Get leave request by ID</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<LeaveResponseDto>>> GetById(int id)
    {
        var result = await _leaveService.GetByIdAsync(id);
        return Ok(ApiResponse<LeaveResponseDto>.Ok(result));
    }

    /// <summary>Get leave balance for an employee for a given year</summary>
    [HttpGet("balance/{employeeId:int}")]
    public async Task<ActionResult<ApiResponse<LeaveBalanceResponseDto>>> GetBalance(
        int employeeId, [FromQuery] int? year)
    {
        var result = await _leaveService.GetBalanceAsync(employeeId, year ?? DateTime.UtcNow.Year);
        return Ok(ApiResponse<LeaveBalanceResponseDto>.Ok(result));
    }

    /// <summary>Apply for leave</summary>
    [HttpPost("apply")]
    public async Task<ActionResult<ApiResponse<LeaveResponseDto>>> Apply([FromBody] ApplyLeaveDto dto)
    {
        var result = await _leaveService.ApplyAsync(dto);
        return Ok(ApiResponse<LeaveResponseDto>.Ok(result, "Leave request submitted successfully."));
    }

    /// <summary>Approve or reject a leave request (Admin, HR only)</summary>
    [HttpPut("{id:int}/approve-reject")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<LeaveResponseDto>>> ApproveOrReject(
        int id, [FromBody] ApproveRejectLeaveDto dto)
    {
        // Get current user ID from JWT claims
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _leaveService.ApproveOrRejectAsync(id, userId, dto);
        return Ok(ApiResponse<LeaveResponseDto>.Ok(result, $"Leave request {dto.Status.ToString().ToLower()}d successfully."));
    }

    /// <summary>Cancel a leave request (employee can cancel their own)</summary>
    [HttpPut("{id:int}/cancel")]
    public async Task<ActionResult<ApiResponse<LeaveResponseDto>>> Cancel(
        int id, [FromQuery] int employeeId)
    {
        var result = await _leaveService.CancelAsync(id, employeeId);
        return Ok(ApiResponse<LeaveResponseDto>.Ok(result, "Leave request cancelled successfully."));
    }
}
