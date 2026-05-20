using AutoMapper;
using EMS.Application.DTOs.Common;
using EMS.Application.DTOs.Department;
using EMS.Application.DTOs.Designation;
using EMS.Application.Interfaces;
using EMS.Domain.Entities;
using EMS.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EMS.Application.Services;

// ── Department Service ────────────────────────────────────────────────────────
public class DepartmentService : IDepartmentService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public DepartmentService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<List<DepartmentResponseDto>> GetAllAsync()
    {
        var departments = await _uow.Departments.Query()
            .Include(d => d.Employees)
            .OrderBy(d => d.Name)
            .ToListAsync();

        return _mapper.Map<List<DepartmentResponseDto>>(departments);
    }

    public async Task<DepartmentResponseDto> GetByIdAsync(int id)
    {
        var department = await _uow.Departments.Query()
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id)
            ?? throw new KeyNotFoundException($"Department with ID {id} not found.");

        return _mapper.Map<DepartmentResponseDto>(department);
    }

    public async Task<List<DropdownDto>> GetDropdownAsync()
    {
        var departments = await _uow.Departments.FindAsync(d => d.IsActive);
        return _mapper.Map<List<DropdownDto>>(departments.OrderBy(d => d.Name).ToList());
    }

    public async Task<DepartmentResponseDto> CreateAsync(CreateDepartmentDto dto)
    {
        if (await _uow.Departments.AnyAsync(d => d.Name.ToLower() == dto.Name.ToLower()))
            throw new InvalidOperationException("A department with this name already exists.");

        var department = new Department
        {
            Name = dto.Name,
            Description = dto.Description,
            IsActive = true
        };

        await _uow.Departments.AddAsync(department);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(department.Id);
    }

    public async Task<DepartmentResponseDto> UpdateAsync(int id, UpdateDepartmentDto dto)
    {
        var department = await _uow.Departments.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Department with ID {id} not found.");

        // Check name conflict with other departments
        if (await _uow.Departments.AnyAsync(d => d.Name.ToLower() == dto.Name.ToLower() && d.Id != id))
            throw new InvalidOperationException("A department with this name already exists.");

        department.Name = dto.Name;
        department.Description = dto.Description;
        department.IsActive = dto.IsActive;

        _uow.Departments.Update(department);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(department.Id);
    }

    public async Task DeleteAsync(int id)
    {
        var department = await _uow.Departments.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Department with ID {id} not found.");

        // Cannot delete if active employees exist
        if (await _uow.Employees.AnyAsync(e => e.DepartmentId == id && e.IsActive))
            throw new InvalidOperationException("Cannot delete a department that has active employees.");

        _uow.Departments.SoftDelete(department);
        await _uow.SaveChangesAsync();
    }
}

// ── Designation Service ───────────────────────────────────────────────────────
public class DesignationService : IDesignationService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public DesignationService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<List<DesignationResponseDto>> GetAllAsync(int? departmentId = null)
    {
        var query = _uow.Designations.Query().Include(d => d.Department);

        if (departmentId.HasValue)
            query = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<Domain.Entities.Designation, Department>)
                    query.Where(d => d.DepartmentId == departmentId.Value);

        var list = await query.OrderBy(d => d.Title).ToListAsync();
        return _mapper.Map<List<DesignationResponseDto>>(list);
    }

    public async Task<DesignationResponseDto> GetByIdAsync(int id)
    {
        var designation = await _uow.Designations.Query()
            .Include(d => d.Department)
            .FirstOrDefaultAsync(d => d.Id == id)
            ?? throw new KeyNotFoundException($"Designation with ID {id} not found.");

        return _mapper.Map<DesignationResponseDto>(designation);
    }

    public async Task<List<DropdownDto>> GetDropdownAsync(int? departmentId = null)
    {
        var query = _uow.Designations.Query().Where(d => d.IsActive);

        if (departmentId.HasValue)
            query = query.Where(d => d.DepartmentId == departmentId.Value);

        var list = await query.OrderBy(d => d.Title).ToListAsync();
        return _mapper.Map<List<DropdownDto>>(list);
    }

    public async Task<DesignationResponseDto> CreateAsync(CreateDesignationDto dto)
    {
        if (!await _uow.Departments.AnyAsync(d => d.Id == dto.DepartmentId && d.IsActive))
            throw new KeyNotFoundException("Department not found.");

        var designation = new Designation
        {
            Title = dto.Title,
            Description = dto.Description,
            DepartmentId = dto.DepartmentId,
            IsActive = true
        };

        await _uow.Designations.AddAsync(designation);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(designation.Id);
    }

    public async Task<DesignationResponseDto> UpdateAsync(int id, UpdateDesignationDto dto)
    {
        var designation = await _uow.Designations.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Designation with ID {id} not found.");

        if (!await _uow.Departments.AnyAsync(d => d.Id == dto.DepartmentId && d.IsActive))
            throw new KeyNotFoundException("Department not found.");

        designation.Title = dto.Title;
        designation.Description = dto.Description;
        designation.DepartmentId = dto.DepartmentId;
        designation.IsActive = dto.IsActive;

        _uow.Designations.Update(designation);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(designation.Id);
    }

    public async Task DeleteAsync(int id)
    {
        var designation = await _uow.Designations.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Designation with ID {id} not found.");

        if (await _uow.Employees.AnyAsync(e => e.DesignationId == id && e.IsActive))
            throw new InvalidOperationException("Cannot delete a designation that has active employees.");

        _uow.Designations.SoftDelete(designation);
        await _uow.SaveChangesAsync();
    }
}
