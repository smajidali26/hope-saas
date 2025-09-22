using Hope.Core.Common;

namespace Hope.Core.Entities;

/// <summary>
/// Department entity representing organizational units within a hotel
/// </summary>
public class Department : AuditableEntity
{
    public string Name { get; set; } = string.Empty; // Housekeeping, Front Desk, Maintenance, etc.
    public string Description { get; set; } = string.Empty;
    public Guid ManagerId { get; set; }
    
    // Navigation properties
    public Staff Manager { get; set; } = null!;
    public ICollection<Staff> Staff { get; set; } = new List<Staff>();
}