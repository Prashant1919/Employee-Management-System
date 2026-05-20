using EMS.Application.DTOs.Attendance;
using EMS.Application.DTOs.Common;
using EMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers;

[ApiController]
[Route("api/attendance")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;

    public AttendanceController(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    /// <summary>Get attendance records with filters and pagination</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<AttendanceResponseDto>>>> GetAll(
        [FromQuery] AttendanceFilterDto filter)
    {
        var result = await _attendanceService.GetAllAsync(filter);
        return Ok(ApiResponse<PagedResponse<AttendanceResponseDto>>.Ok(result));
    }

    /// <summary>Get today's attendance for an employee - used by Angular dashboard</summary>
    [HttpGet("today/{employeeId:int}")]
    public async Task<ActionResult<ApiResponse<AttendanceResponseDto?>>> GetToday(int employeeId)
    {
        var result = await _attendanceService.GetTodayAsync(employeeId);
        return Ok(ApiResponse<AttendanceResponseDto?>.Ok(result));
    }

    /// <summary>Mark check-in for an employee</summary>
    [HttpPost("check-in")]
    public async Task<ActionResult<ApiResponse<AttendanceResponseDto>>> CheckIn([FromBody] CheckInDto dto)
    {
        var result = await _attendanceService.CheckInAsync(dto);
        return Ok(ApiResponse<AttendanceResponseDto>.Ok(result, "Check-in recorded successfully."));
    }

    /// <summary>Mark check-out for an employee - auto-calculates working hours</summary>
    [HttpPost("check-out")]
    public async Task<ActionResult<ApiResponse<AttendanceResponseDto>>> CheckOut([FromBody] CheckOutDto dto)
    {
        var result = await _attendanceService.CheckOutAsync(dto);
        return Ok(ApiResponse<AttendanceResponseDto>.Ok(result, "Check-out recorded successfully."));
    }

    /// <summary>Bulk mark attendance for multiple employees (Admin, HR only)</summary>
    [HttpPost("bulk-mark")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<string>>> BulkMark([FromBody] BulkAttendanceDto dto)
    {
        await _attendanceService.BulkMarkAsync(dto);
        return Ok(ApiResponse<string>.Ok($"Attendance marked for {dto.Records.Count} employee(s)."));
    }
}
