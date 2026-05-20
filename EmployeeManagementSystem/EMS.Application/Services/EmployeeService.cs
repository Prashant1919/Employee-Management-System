using AutoMapper;
using EMS.Application.DTOs.Common;
using EMS.Application.DTOs.Employee;
using EMS.Application.Interfaces;
using EMS.Domain.Entities;
using EMS.Domain.Enums;
using EMS.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EMS.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public EmployeeService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<EmployeeResponseDto> GetByIdAsync(int id)
    {
        var employee = await _uow.Employees.Query()
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .FirstOrDefaultAsync(e => e.Id == id)
            ?? throw new KeyNotFoundException($"Employee with ID {id} not found.");

        return _mapper.Map<EmployeeResponseDto>(employee);
    }

    public async Task<PagedResponse<EmployeeResponseDto>> GetAllAsync(EmployeeFilterDto filter)
    {
        var query = _uow.Employees.Query()
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var keyword = filter.Search.ToLower().Trim();
            query = query.Where(e =>
                e.FirstName.ToLower().Contains(keyword) ||
                e.LastName.ToLower().Contains(keyword)  ||
                e.Email.ToLower().Contains(keyword)     ||
                e.EmployeeCode.ToLower().Contains(keyword));
        }

        if (filter.DepartmentId.HasValue)
            query = query.Where(e => e.DepartmentId == filter.DepartmentId.Value);

        if (filter.DesignationId.HasValue)
            query = query.Where(e => e.DesignationId == filter.DesignationId.Value);

        if (filter.IsActive.HasValue)
            query = query.Where(e => e.IsActive == filter.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(filter.EmploymentType) &&
            Enum.TryParse<EmploymentType>(filter.EmploymentType, out var empType))
            query = query.Where(e => e.EmploymentType == empType);

        var totalCount = await query.CountAsync();

        // Pagination
        var employees = await query
            .OrderBy(e => e.FirstName)
            .ThenBy(e => e.LastName)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResponse<EmployeeResponseDto>
        {
            Data = _mapper.Map<List<EmployeeResponseDto>>(employees),
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<List<DropdownDto>> GetDropdownAsync()
    {
        var employees = await _uow.Employees.FindAsync(e => e.IsActive);
        return _mapper.Map<List<DropdownDto>>(employees);
    }

    public async Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto)
    {
        // Validate email uniqueness
        if (await _uow.Employees.AnyAsync(e => e.Email == dto.Email))
            throw new InvalidOperationException("An employee with this email already exists.");

        // Validate department exists
        if (!await _uow.Departments.AnyAsync(d => d.Id == dto.DepartmentId && d.IsActive))
            throw new KeyNotFoundException("Department not found.");

        // Validate designation exists
        if (!await _uow.Designations.AnyAsync(d => d.Id == dto.DesignationId && d.IsActive))
            throw new KeyNotFoundException("Designation not found.");

        var employee = new Employee
        {
            EmployeeCode = await GenerateEmployeeCodeAsync(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            DateOfBirth = dto.DateOfBirth,
            DateOfJoining = dto.DateOfJoining,
            Address = dto.Address,
            Gender = dto.Gender,
            EmploymentType = dto.EmploymentType,
            BasicSalary = dto.BasicSalary,
            DepartmentId = dto.DepartmentId,
            DesignationId = dto.DesignationId,
            IsActive = true
        };

        await _uow.Employees.AddAsync(employee);
        await _uow.SaveChangesAsync();

        // Initialize leave balances for current year
        await InitLeaveBalancesAsync(employee.Id, DateTime.UtcNow.Year);

        return await GetByIdAsync(employee.Id);
    }

    public async Task<EmployeeResponseDto> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        var employee = await _uow.Employees.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Employee with ID {id} not found.");

        if (!await _uow.Departments.AnyAsync(d => d.Id == dto.DepartmentId && d.IsActive))
            throw new KeyNotFoundException("Department not found.");

        if (!await _uow.Designations.AnyAsync(d => d.Id == dto.DesignationId && d.IsActive))
            throw new KeyNotFoundException("Designation not found.");

        // Update fields manually for clarity
        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Phone = dto.Phone;
        employee.DateOfBirth = dto.DateOfBirth;
        employee.Address = dto.Address;
        employee.Gender = dto.Gender;
        employee.EmploymentType = dto.EmploymentType;
        employee.BasicSalary = dto.BasicSalary;
        employee.DepartmentId = dto.DepartmentId;
        employee.DesignationId = dto.DesignationId;
        employee.IsActive = dto.IsActive;

        _uow.Employees.Update(employee);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(employee.Id);
    }

    public async Task DeleteAsync(int id)
    {
        var employee = await _uow.Employees.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Employee with ID {id} not found.");

        _uow.Employees.SoftDelete(employee);
        await _uow.SaveChangesAsync();
    }

    public async Task<bool> ToggleStatusAsync(int id)
    {
        var employee = await _uow.Employees.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Employee with ID {id} not found.");

        employee.IsActive = !employee.IsActive;
        _uow.Employees.Update(employee);
        await _uow.SaveChangesAsync();

        return employee.IsActive;
    }

    // ── Private Helpers ───────────────────────────────────────────────────────

    private async Task<string> GenerateEmployeeCodeAsync()
    {
        // Count ALL employees including deleted ones for unique code
        var count = await _uow.Employees.Query().IgnoreQueryFilters().CountAsync();
        return $"EMP{(count + 1):D4}";  // EMP0001, EMP0002, ...
    }

    private async Task InitLeaveBalancesAsync(int employeeId, int year)
    {
        var balances = new List<LeaveBalance>
        {
            new() { EmployeeId = employeeId, LeaveType = LeaveType.Casual,  Year = year, TotalAllotted = 12 },
            new() { EmployeeId = employeeId, LeaveType = LeaveType.Sick,    Year = year, TotalAllotted = 7  },
            new() { EmployeeId = employeeId, LeaveType = LeaveType.Annual,  Year = year, TotalAllotted = 15 },
            new() { EmployeeId = employeeId, LeaveType = LeaveType.Unpaid,  Year = year, TotalAllotted = 0  }
        };

        await _uow.LeaveBalances.AddRangeAsync(balances);
        await _uow.SaveChangesAsync();
    }
}
