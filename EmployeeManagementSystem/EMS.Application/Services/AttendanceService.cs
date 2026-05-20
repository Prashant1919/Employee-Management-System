using AutoMapper;
using EMS.Application.DTOs.Attendance;
using EMS.Application.DTOs.Common;
using EMS.Application.Interfaces;
using EMS.Domain.Entities;
using EMS.Domain.Enums;
using EMS.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EMS.Application.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public AttendanceService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<AttendanceResponseDto> CheckInAsync(CheckInDto dto)
    {
        // Validate employee exists
        if (!await _uow.Employees.AnyAsync(e => e.Id == dto.EmployeeId && e.IsActive))
            throw new KeyNotFoundException("Employee not found or inactive.");

        // Cannot check in twice on same day
        if (await _uow.Attendances.AnyAsync(a => a.EmployeeId == dto.EmployeeId && a.Date == dto.Date))
            throw new InvalidOperationException("Attendance is already marked for this date.");

        var attendance = new Attendance
        {
            EmployeeId = dto.EmployeeId,
            Date = dto.Date,
            CheckIn = dto.CheckIn,
            Status = AttendanceStatus.Present
        };

        await _uow.Attendances.AddAsync(attendance);
        await _uow.SaveChangesAsync();

        return await GetWithEmployeeAsync(attendance.Id);
    }

    public async Task<AttendanceResponseDto> CheckOutAsync(CheckOutDto dto)
    {
        var attendance = await _uow.Attendances.FirstOrDefaultAsync(
            a => a.EmployeeId == dto.EmployeeId && a.Date == dto.Date)
            ?? throw new KeyNotFoundException("No check-in found for this employee on this date.");

        if (attendance.CheckOut.HasValue)
            throw new InvalidOperationException("Employee has already checked out today.");

        attendance.CheckOut = dto.CheckOut;

        // Calculate working hours
        if (attendance.CheckIn.HasValue)
        {
            var totalMinutes = (dto.CheckOut.ToTimeSpan() - attendance.CheckIn.Value.ToTimeSpan()).TotalMinutes;
            attendance.WorkingHours = Math.Round(totalMinutes / 60.0, 2);

            // Less than 4 hours = half day
            attendance.Status = attendance.WorkingHours < 4
                ? AttendanceStatus.HalfDay
                : AttendanceStatus.Present;
        }

        _uow.Attendances.Update(attendance);
        await _uow.SaveChangesAsync();

        return await GetWithEmployeeAsync(attendance.Id);
    }

    public async Task<AttendanceResponseDto?> GetTodayAsync(int employeeId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var attendance = await _uow.Attendances.Query()
            .Include(a => a.Employee)
            .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date == today);

        return attendance == null ? null : _mapper.Map<AttendanceResponseDto>(attendance);
    }

    public async Task<PagedResponse<AttendanceResponseDto>> GetAllAsync(AttendanceFilterDto filter)
    {
        var query = _uow.Attendances.Query()
            .Include(a => a.Employee)
            .AsQueryable();

        if (filter.EmployeeId.HasValue)
            query = query.Where(a => a.EmployeeId == filter.EmployeeId.Value);

        if (filter.FromDate.HasValue)
            query = query.Where(a => a.Date >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(a => a.Date <= filter.ToDate.Value);

        if (filter.Status.HasValue)
            query = query.Where(a => a.Status == filter.Status.Value);

        var total = await query.CountAsync();

        var list = await query
            .OrderByDescending(a => a.Date)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResponse<AttendanceResponseDto>
        {
            Data = _mapper.Map<List<AttendanceResponseDto>>(list),
            TotalCount = total,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task BulkMarkAsync(BulkAttendanceDto dto)
    {
        foreach (var item in dto.Records)
        {
            var existing = await _uow.Attendances.FirstOrDefaultAsync(
                a => a.EmployeeId == item.EmployeeId && a.Date == dto.Date);

            if (existing != null)
            {
                // Update existing record
                existing.Status = item.Status;
                existing.Remarks = item.Remarks;
                _uow.Attendances.Update(existing);
            }
            else
            {
                // Create new record
                await _uow.Attendances.AddAsync(new Attendance
                {
                    EmployeeId = item.EmployeeId,
                    Date = dto.Date,
                    Status = item.Status,
                    Remarks = item.Remarks
                });
            }
        }

        await _uow.SaveChangesAsync();
    }

    // ── Private Helpers ───────────────────────────────────────────────────────

    private async Task<AttendanceResponseDto> GetWithEmployeeAsync(int id)
    {
        var attendance = await _uow.Attendances.Query()
            .Include(a => a.Employee)
            .FirstAsync(a => a.Id == id);

        return _mapper.Map<AttendanceResponseDto>(attendance);
    }
}
