using Hope.Core.Common;

namespace Hope.Core.Entities;

/// <summary>
/// Staff entity representing hotel employees
/// </summary>
public class Staff : AuditableEntity
{
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public Guid HotelId { get; set; }
    public Guid DepartmentId { get; set; }
    public StaffRole Role { get; set; }
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation properties
    public Hotel Hotel { get; set; } = null!;
    public Department Department { get; set; } = null!;
    public ICollection<WorkShift> WorkShifts { get; set; } = new List<WorkShift>();
    public ICollection<MaintenanceRequest> AssignedMaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
    public ICollection<MaintenanceRequest> ReportedMaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
}