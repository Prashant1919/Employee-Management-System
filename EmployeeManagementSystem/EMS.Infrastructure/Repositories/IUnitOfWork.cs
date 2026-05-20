using EMS.Domain.Entities;
using EMS.Infrastructure.Repositories;

namespace EMS.Infrastructure.Repositories;

// Unit of Work groups all repositories
// One SaveChanges() saves everything at once (transaction-like)
public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Employee> Employees { get; }
    IGenericRepository<Department> Departments { get; }
    IGenericRepository<Designation> Designations { get; }
    IGenericRepository<User> Users { get; }
    IGenericRepository<Attendance> Attendances { get; }
    IGenericRepository<LeaveRequest> LeaveRequests { get; }
    IGenericRepository<LeaveBalance> LeaveBalances { get; }
    IGenericRepository<PayrollRecord> PayrollRecords { get; }

    Task<int> SaveChangesAsync();
}
