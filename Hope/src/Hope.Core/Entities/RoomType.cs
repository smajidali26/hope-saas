using Hope.Core.Common;

namespace Hope.Core.Entities;

/// <summary>
/// Room type entity defining different categories of rooms
/// </summary>
public class RoomType : AuditableEntity
{
    public string Name { get; set; } = string.Empty; // Single, Double, Suite, etc.
    public string Description { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal BasePrice { get; set; }
    public int Size { get; set; } // in square meters
    public string Amenities { get; set; } = string.Empty; // JSON or comma-separated
    
    // Navigation properties
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}