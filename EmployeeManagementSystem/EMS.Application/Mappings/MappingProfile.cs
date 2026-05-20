using AutoMapper;
using EMS.Application.DTOs.Attendance;
using EMS.Application.DTOs.Common;
using EMS.Application.DTOs.Department;
using EMS.Application.DTOs.Designation;
using EMS.Application.DTOs.Employee;
using EMS.Application.DTOs.Leave;
using EMS.Application.DTOs.Payroll;
using EMS.Domain.Entities;

namespace EMS.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ── Employee ──────────────────────────────────────────────────────────
        CreateMap<Employee, EmployeeResponseDto>()
            .ForMember(d => d.FullName,          o => o.MapFrom(s => $"{s.FirstName} {s.LastName}"))
            .ForMember(d => d.DepartmentName,    o => o.MapFrom(s => s.Department.Name))
            .ForMember(d => d.DesignationTitle,  o => o.MapFrom(s => s.Designation.Title))
            .ForMember(d => d.Gender,            o => o.MapFrom(s => s.Gender.ToString()))
            .ForMember(d => d.EmploymentType,    o => o.MapFrom(s => s.EmploymentType.ToString()));

        CreateMap<Employee, DropdownDto>()
            .ForMember(d => d.Label, o => o.MapFrom(s => $"{s.FirstName} {s.LastName} ({s.EmployeeCode})"));

        // ── Department ────────────────────────────────────────────────────────
        CreateMap<Department, DepartmentResponseDto>()
            .ForMember(d => d.TotalEmployees, o => o.MapFrom(s => s.Employees.Count(e => e.IsActive && !e.IsDeleted)));

        CreateMap<Department, DropdownDto>()
            .ForMember(d => d.Label, o => o.MapFrom(s => s.Name));

        // ── Designation ───────────────────────────────────────────────────────
        CreateMap<Designation, DesignationResponseDto>()
            .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department.Name));

        CreateMap<Designation, DropdownDto>()
            .ForMember(d => d.Label, o => o.MapFrom(s => s.Title));

        // ── Attendance ────────────────────────────────────────────────────────
        CreateMap<Attendance, AttendanceResponseDto>()
            .ForMember(d => d.EmployeeName, o => o.MapFrom(s => $"{s.Employee.FirstName} {s.Employee.LastName}"))
            .ForMember(d => d.EmployeeCode, o => o.MapFrom(s => s.Employee.EmployeeCode))
            .ForMember(d => d.Status,       o => o.MapFrom(s => s.Status.ToString()));

        // ── Leave ─────────────────────────────────────────────────────────────
        CreateMap<LeaveRequest, LeaveResponseDto>()
            .ForMember(d => d.EmployeeName,    o => o.MapFrom(s => $"{s.Employee.FirstName} {s.Employee.LastName}"))
            .ForMember(d => d.EmployeeCode,    o => o.MapFrom(s => s.Employee.EmployeeCode))
            .ForMember(d => d.LeaveType,       o => o.MapFrom(s => s.LeaveType.ToString()))
            .ForMember(d => d.Status,          o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.ApprovedByEmail, o => o.MapFrom(s => s.ApprovedBy != null ? s.ApprovedBy.Email : null));

        CreateMap<LeaveBalance, LeaveBalanceItemDto>()
            .ForMember(d => d.LeaveType,  o => o.MapFrom(s => s.LeaveType.ToString()))
            .ForMember(d => d.Remaining,  o => o.MapFrom(s => s.TotalAllotted - s.Used));

        // ── Payroll ───────────────────────────────────────────────────────────
        CreateMap<PayrollRecord, PayrollResponseDto>()
            .ForMember(d => d.EmployeeName,    o => o.MapFrom(s => $"{s.Employee.FirstName} {s.Employee.LastName}"))
            .ForMember(d => d.EmployeeCode,    o => o.MapFrom(s => s.Employee.EmployeeCode))
            .ForMember(d => d.DepartmentName,  o => o.MapFrom(s => s.Employee.Department.Name))
            .ForMember(d => d.DesignationTitle,o => o.MapFrom(s => s.Employee.Designation.Title))
            .ForMember(d => d.MonthName,       o => o.MapFrom(s => new DateTime(s.Year, s.Month, 1).ToString("MMMM")));
    }
}
