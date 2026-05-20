using EMS.Domain.Entities;
using EMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EMS.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Tables
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Designation> Designations => Set<Designation>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
    public DbSet<PayrollRecord> PayrollRecords => Set<PayrollRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Soft Delete Global Filters ────────────────────────────────────────
        // These filters automatically exclude IsDeleted = true records from all queries
        modelBuilder.Entity<Employee>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Department>().HasQueryFilter(d => !d.IsDeleted);
        modelBuilder.Entity<Designation>().HasQueryFilter(d => !d.IsDeleted);
        modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);

        // ── Department ────────────────────────────────────────────────────────
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // ── Designation ───────────────────────────────────────────────────────
        modelBuilder.Entity<Designation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(100);

            entity.HasOne(e => e.Department)
                  .WithMany(d => d.Designations)
                  .HasForeignKey(e => e.DepartmentId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Employee ──────────────────────────────────────────────────────────
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EmployeeCode).IsRequired().HasMaxLength(20);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(15);
            entity.Property(e => e.BasicSalary).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Gender).HasConversion<string>();
            entity.Property(e => e.EmploymentType).HasConversion<string>();
            entity.Ignore(e => e.FullName); // Computed property, not in DB

            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.EmployeeCode).IsUnique();

            entity.HasOne(e => e.Department)
                  .WithMany(d => d.Employees)
                  .HasForeignKey(e => e.DepartmentId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Designation)
                  .WithMany(d => d.Employees)
                  .HasForeignKey(e => e.DesignationId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ── User ──────────────────────────────────────────────────────────────
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.Role).HasConversion<string>();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.HasOne(u => u.Employee)
                  .WithOne(e => e.User)
                  .HasForeignKey<User>(u => u.EmployeeId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // ── Attendance ────────────────────────────────────────────────────────
        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status).HasConversion<string>();

            // One record per employee per day
            entity.HasIndex(e => new { e.EmployeeId, e.Date }).IsUnique();

            entity.HasOne(e => e.Employee)
                  .WithMany(e => e.Attendances)
                  .HasForeignKey(e => e.EmployeeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ── LeaveRequest ──────────────────────────────────────────────────────
        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.LeaveType).HasConversion<string>();
            entity.Property(e => e.Status).HasConversion<string>();
            entity.Property(e => e.Reason).IsRequired().HasMaxLength(500);

            entity.HasOne(e => e.Employee)
                  .WithMany(e => e.LeaveRequests)
                  .HasForeignKey(e => e.EmployeeId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ApprovedBy)
                  .WithMany()
                  .HasForeignKey(e => e.ApprovedById)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // ── LeaveBalance ──────────────────────────────────────────────────────
        modelBuilder.Entity<LeaveBalance>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.LeaveType).HasConversion<string>();
            entity.Ignore(e => e.Remaining); // Computed property, not in DB

            // One balance per employee per leave type per year
            entity.HasIndex(e => new { e.EmployeeId, e.LeaveType, e.Year }).IsUnique();

            entity.HasOne(e => e.Employee)
                  .WithMany(e => e.LeaveBalances)
                  .HasForeignKey(e => e.EmployeeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ── PayrollRecord ─────────────────────────────────────────────────────
        modelBuilder.Entity<PayrollRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.BasicSalary).HasColumnType("decimal(18,2)");
            entity.Property(e => e.HRA).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TransportAllowance).HasColumnType("decimal(18,2)");
            entity.Property(e => e.OtherAllowances).HasColumnType("decimal(18,2)");
            entity.Property(e => e.GrossSalary).HasColumnType("decimal(18,2)");
            entity.Property(e => e.PFDeduction).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TaxDeduction).HasColumnType("decimal(18,2)");
            entity.Property(e => e.OtherDeductions).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalDeductions).HasColumnType("decimal(18,2)");
            entity.Property(e => e.NetSalary).HasColumnType("decimal(18,2)");

            // One payroll record per employee per month per year
            entity.HasIndex(e => new { e.EmployeeId, e.Month, e.Year }).IsUnique();

            entity.HasOne(e => e.Employee)
                  .WithMany(e => e.PayrollRecords)
                  .HasForeignKey(e => e.EmployeeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ── Seed Data ─────────────────────────────────────────────────────────
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var now = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // Departments
        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "Information Technology", Description = "IT Department", IsActive = true, CreatedAt = now },
            new Department { Id = 2, Name = "Human Resources", Description = "HR Department", IsActive = true, CreatedAt = now },
            new Department { Id = 3, Name = "Finance", Description = "Finance & Accounts", IsActive = true, CreatedAt = now },
            new Department { Id = 4, Name = "Operations", Description = "Operations Department", IsActive = true, CreatedAt = now }
        );

        // Designations
        modelBuilder.Entity<Designation>().HasData(
            new Designation { Id = 1, Title = "Software Engineer",        DepartmentId = 1, IsActive = true, CreatedAt = now },
            new Designation { Id = 2, Title = "Senior Software Engineer", DepartmentId = 1, IsActive = true, CreatedAt = now },
            new Designation { Id = 3, Title = "Tech Lead",               DepartmentId = 1, IsActive = true, CreatedAt = now },
            new Designation { Id = 4, Title = "HR Executive",            DepartmentId = 2, IsActive = true, CreatedAt = now },
            new Designation { Id = 5, Title = "HR Manager",              DepartmentId = 2, IsActive = true, CreatedAt = now },
            new Designation { Id = 6, Title = "Finance Executive",       DepartmentId = 3, IsActive = true, CreatedAt = now },
            new Designation { Id = 7, Title = "Finance Manager",         DepartmentId = 3, IsActive = true, CreatedAt = now },
            new Designation { Id = 8, Title = "Operations Executive",    DepartmentId = 4, IsActive = true, CreatedAt = now }
        );

        // Default Admin user - password: Admin@123
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Email = "admin@company.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = UserRole.Admin,
                IsActive = true,
                EmployeeId = null,
                CreatedAt = now
            }
        );
    }
}
