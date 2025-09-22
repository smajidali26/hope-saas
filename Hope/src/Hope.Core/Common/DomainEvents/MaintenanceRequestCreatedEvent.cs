using Hope.Core.Entities;

namespace Hope.Core.Common.DomainEvents;

/// <summary>
/// Domain event triggered when a maintenance request is created
/// </summary>
public class MaintenanceRequestCreatedEvent : DomainEvent
{
    public Guid MaintenanceRequestId { get; private set; }
    public Guid RoomId { get; private set; }
    public MaintenancePriority Priority { get; private set; }
    public string Description { get; private set; }

    public MaintenanceRequestCreatedEvent(Guid maintenanceRequestId, Guid roomId, 
        MaintenancePriority priority, string description)
    {
        MaintenanceRequestId = maintenanceRequestId;
        RoomId = roomId;
        Priority = priority;
        Description = description;
    }
}