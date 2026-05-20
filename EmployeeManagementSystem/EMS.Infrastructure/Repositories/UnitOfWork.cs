using EMS.Domain.Entities;
using EMS.Infrastructure.Data;

namespace EMS.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    // Lazy initialization - repository created only when first accessed
    private IGenericRepository<Employee>? _employees;
    private IGenericRepository<Department>? _departments;
    private IGenericRepository<Designation>? _designations;
    private IGenericRepository<User>? _users;
    private IGenericRepository<Attendance>? _attendances;
    private IGenericRepository<LeaveRequest>? _leaveRequests;
    private IGenericRepository<LeaveBalance>? _leaveBalances;
    private IGenericRepository<PayrollRecord>? _payrollRecords;

    public UnitOfWork(AppDbContext context) => _context = context;

    public IGenericRepository<Employee> Employees
        => _employees ??= new GenericRepository<Employee>(_context);

    public IGenericRepository<Department> Departments
        => _departments ??= new GenericRepository<Department>(_context);

    public IGenericRepository<Designation> Designations
        => _designations ??= new GenericRepository<Designation>(_context);

    public IGenericRepository<User> Users
        => _users ??= new GenericRepository<User>(_context);

    public IGenericRepository<Attendance> Attendances
        => _attendances ??= new GenericRepository<Attendance>(_context);

    public IGenericRepository<LeaveRequest> LeaveRequests
        => _leaveRequests ??= new GenericRepository<LeaveRequest>(_context);

    public IGenericRepository<LeaveBalance> LeaveBalances
        => _leaveBalances ??= new GenericRepository<LeaveBalance>(_context);

    public IGenericRepository<PayrollRecord> PayrollRecords
        => _payrollRecords ??= new GenericRepository<PayrollRecord>(_context);

    // All changes across all repositories saved in one call
    public async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}
