using AutoMapper;
using EMS.Application.DTOs.Common;
using EMS.Application.DTOs.Payroll;
using EMS.Application.Interfaces;
using EMS.Domain.Entities;
using EMS.Domain.Enums;
using EMS.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EMS.Application.Services;

public class PayrollService : IPayrollService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public PayrollService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<PayrollResponseDto> GenerateAsync(GeneratePayrollDto dto)
    {
        var employee = await _uow.Employees.Query()
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .FirstOrDefaultAsync(e => e.Id == dto.EmployeeId && e.IsActive)
            ?? throw new KeyNotFoundException("Employee not found or inactive.");

        // Cannot generate payroll twice for same month/year
        if (await _uow.PayrollRecords.AnyAsync(
            p => p.EmployeeId == dto.EmployeeId && p.Month == dto.Month && p.Year == dto.Year))
            throw new InvalidOperationException(
                $"Payroll already generated for {new DateTime(dto.Year, dto.Month, 1):MMMM yyyy}.");

        // ── Salary Calculations ───────────────────────────────────────────────
        var basicSalary = dto.OverrideBasicSalary ?? employee.BasicSalary;
        var hra = Math.Round(basicSalary * 0.40m, 2);         // 40% HRA
        var transport = 1600m;                                  // Fixed transport allowance
        var grossSalary = basicSalary + hra + transport + dto.OtherAllowances;

        var pf = Math.Round(basicSalary * 0.12m, 2);          // 12% PF deduction
        var tax = Math.Round(CalculateMonthlyTax(grossSalary * 12), 2);
        var totalDeductions = pf + tax + dto.OtherDeductions;
        var netSalary = grossSalary - totalDeductions;

        // ── Attendance Summary ────────────────────────────────────────────────
        var workingDays = GetWorkingDays(dto.Year, dto.Month);
        var attendances = await _uow.Attendances.FindAsync(
            a => a.EmployeeId == dto.EmployeeId &&
                 a.Date.Year == dto.Year &&
                 a.Date.Month == dto.Month);

        var presentDays = attendances.Count(a => a.Status == AttendanceStatus.Present);
        var halfDays = attendances.Count(a => a.Status == AttendanceStatus.HalfDay);
        var leaveDays = attendances.Count(a => a.Status == AttendanceStatus.OnLeave);
        var effectivePresent = presentDays + (int)Math.Floor(halfDays / 2.0);

        var payroll = new PayrollRecord
        {
            EmployeeId = dto.EmployeeId,
            Month = dto.Month,
            Year = dto.Year,
            BasicSalary = basicSalary,
            HRA = hra,
            TransportAllowance = transport,
            OtherAllowances = dto.OtherAllowances,
            GrossSalary = grossSalary,
            PFDeduction = pf,
            TaxDeduction = tax,
            OtherDeductions = dto.OtherDeductions,
            TotalDeductions = Math.Round(totalDeductions, 2),
            NetSalary = Math.Round(netSalary, 2),
            WorkingDays = workingDays,
            PresentDays = effectivePresent,
            LeaveDays = leaveDays,
            IsPaid = false,
            Remarks = dto.Remarks
        };

        await _uow.PayrollRecords.AddAsync(payroll);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(payroll.Id);
    }

    public async Task<PayrollResponseDto> GetByIdAsync(int id)
    {
        var payroll = await _uow.PayrollRecords.Query()
            .Include(p => p.Employee).ThenInclude(e => e.Department)
            .Include(p => p.Employee).ThenInclude(e => e.Designation)
            .FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new KeyNotFoundException($"Payroll record with ID {id} not found.");

        return _mapper.Map<PayrollResponseDto>(payroll);
    }

    public async Task<PagedResponse<PayrollResponseDto>> GetAllAsync(PayrollFilterDto filter)
    {
        var query = _uow.PayrollRecords.Query()
            .Include(p => p.Employee).ThenInclude(e => e.Department)
            .Include(p => p.Employee).ThenInclude(e => e.Designation)
            .AsQueryable();

        if (filter.EmployeeId.HasValue)
            query = query.Where(p => p.EmployeeId == filter.EmployeeId.Value);

        if (filter.Month.HasValue)
            query = query.Where(p => p.Month == filter.Month.Value);

        if (filter.Year.HasValue)
            query = query.Where(p => p.Year == filter.Year.Value);

        if (filter.IsPaid.HasValue)
            query = query.Where(p => p.IsPaid == filter.IsPaid.Value);

        var total = await query.CountAsync();

        var list = await query
            .OrderByDescending(p => p.Year)
            .ThenByDescending(p => p.Month)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResponse<PayrollResponseDto>
        {
            Data = _mapper.Map<List<PayrollResponseDto>>(list),
            TotalCount = total,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<PayrollResponseDto> MarkAsPaidAsync(int payrollId)
    {
        var payroll = await _uow.PayrollRecords.GetByIdAsync(payrollId)
            ?? throw new KeyNotFoundException("Payroll record not found.");

        if (payroll.IsPaid)
            throw new InvalidOperationException("This payroll is already marked as paid.");

        payroll.IsPaid = true;
        payroll.PaidOn = DateTime.UtcNow;
        _uow.PayrollRecords.Update(payroll);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(payrollId);
    }

    // ── Private Helpers ───────────────────────────────────────────────────────

    // Count working days in a month (Mon-Fri only)
    private static int GetWorkingDays(int year, int month)
    {
        var days = DateTime.DaysInMonth(year, month);
        var count = 0;
        for (var d = 1; d <= days; d++)
        {
            var day = new DateTime(year, month, d).DayOfWeek;
            if (day != DayOfWeek.Saturday && day != DayOfWeek.Sunday)
                count++;
        }
        return count;
    }

    // Simplified Indian new tax regime (FY 2024-25)
    private static decimal CalculateMonthlyTax(decimal annualGross)
    {
        decimal annualTax = annualGross switch
        {
            <= 300000  => 0,
            <= 600000  => (annualGross - 300000) * 0.05m,
            <= 900000  => 15000 + (annualGross - 600000) * 0.10m,
            <= 1200000 => 45000 + (annualGross - 900000) * 0.15m,
            <= 1500000 => 90000 + (annualGross - 1200000) * 0.20m,
            _          => 150000 + (annualGross - 1500000) * 0.30m
        };

        return annualTax / 12; // Monthly
    }
}
