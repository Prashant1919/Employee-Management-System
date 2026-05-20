namespace EMS.Domain.Enums;

public enum UserRole
{
    Admin = 1,
    HR = 2,
    Employee = 3
}

public enum Gender
{
    Male = 1,
    Female = 2,
    Other = 3
}

public enum EmploymentType
{
    FullTime = 1,
    PartTime = 2,
    Contract = 3,
    Intern = 4
}

public enum LeaveType
{
    Casual = 1,
    Sick = 2,
    Annual = 3,
    Maternity = 4,
    Unpaid = 5
}

public enum LeaveStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Cancelled = 4
}

public enum AttendanceStatus
{
    Present = 1,
    Absent = 2,
    HalfDay = 3,
    OnLeave = 4,
    Holiday = 5
}
