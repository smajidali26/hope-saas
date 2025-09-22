using Hope.Core.Common;

namespace Hope.Core.Entities;

/// <summary>
/// Work shift entity for staff scheduling
/// </summary>
public class WorkShift : AuditableEntity
{
    public Guid StaffId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public ShiftType ShiftType { get; set; }
    public string Notes { get; set; } = string.Empty;
    
    // Navigation properties
    public Staff Staff { get; set; } = null!;
}