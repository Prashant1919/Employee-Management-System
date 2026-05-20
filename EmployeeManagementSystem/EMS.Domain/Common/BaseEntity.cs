namespace EMS.Domain.Common;

// All entities inherit from this
// Id, CreatedAt, UpdatedAt, IsDeleted are available in every table
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; } = false;
}
