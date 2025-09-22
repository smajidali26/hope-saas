using Hope.Core.Common;

namespace Hope.Core.Entities.Events;

/// <summary>
/// Event service entity for additional services during events with enhanced functionality
/// </summary>
public class EventService : AuditableEntity
{
    public Guid EventId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public EventServiceCategory Category { get; set; }
    public string ProviderName { get; set; } = string.Empty;
    public string ProviderContact { get; set; } = string.Empty;
    public DateTime? ServiceDate { get; set; }
    public TimeSpan? ServiceStartTime { get; set; }
    public TimeSpan? ServiceEndTime { get; set; }
    public EventServiceStatus Status { get; set; }
    public string Requirements { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public bool IsExternalProvider { get; set; }
    public bool RequiresSetup { get; set; }
    public TimeSpan? SetupDuration { get; set; }
    public bool RequiresTeardown { get; set; }
    public TimeSpan? TeardownDuration { get; set; }
    public decimal? SetupCost { get; set; }
    public decimal? TeardownCost { get; set; }
    public bool IsConfirmed { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public Guid? ConfirmedByUserId { get; set; }
    public string CancellationReason { get; set; } = string.Empty;
    public DateTime? CancelledAt { get; set; }
    public bool IsPaid { get; set; }
    public DateTime? PaidAt { get; set; }
    public string PaymentReference { get; set; } = string.Empty;
    
    // Navigation properties
    public Event Event { get; set; } = null!;

    // Computed properties
    public decimal TotalCostWithExtras => TotalPrice + (SetupCost ?? 0) + (TeardownCost ?? 0);
    public DateTime? EstimatedStartDateTime => ServiceDate?.Add(ServiceStartTime ?? TimeSpan.Zero);
    public DateTime? EstimatedEndDateTime => ServiceDate?.Add(ServiceEndTime ?? TimeSpan.Zero);
    public TimeSpan? ServiceDuration => ServiceEndTime - ServiceStartTime;

    // Business logic methods
    public void CalculateTotalPrice()
    {
        TotalPrice = Quantity * UnitPrice;
    }

    public void Confirm(Guid confirmedByUserId)
    {
        if (!IsConfirmed)
        {
            IsConfirmed = true;
            ConfirmedAt = DateTime.UtcNow;
            ConfirmedByUserId = confirmedByUserId;
            Status = EventServiceStatus.Confirmed;
        }
    }

    public void Cancel(string reason)
    {
        Status = EventServiceStatus.Cancelled;
        CancellationReason = reason;
        CancelledAt = DateTime.UtcNow;
    }

    public void MarkAsCompleted()
    {
        if (Status == EventServiceStatus.InProgress)
        {
            Status = EventServiceStatus.Completed;
        }
    }

    public void StartService()
    {
        if (Status == EventServiceStatus.Confirmed)
        {
            Status = EventServiceStatus.InProgress;
        }
    }

    public void ProcessPayment(string paymentReference)
    {
        IsPaid = true;
        PaidAt = DateTime.UtcNow;
        PaymentReference = paymentReference;
    }

    public bool IsScheduleValid()
    {
        if (!ServiceDate.HasValue || !ServiceStartTime.HasValue || !ServiceEndTime.HasValue)
            return false;

        return ServiceEndTime > ServiceStartTime;
    }

    public DateTime? GetEarliestRequiredArrival()
    {
        if (!ServiceDate.HasValue || !ServiceStartTime.HasValue)
            return null;

        var serviceStart = ServiceDate.Value.Add(ServiceStartTime.Value);
        
        if (RequiresSetup && SetupDuration.HasValue)
        {
            return serviceStart.Subtract(SetupDuration.Value);
        }

        return serviceStart;
    }

    public DateTime? GetLatestDeparture()
    {
        if (!ServiceDate.HasValue || !ServiceEndTime.HasValue)
            return null;

        var serviceEnd = ServiceDate.Value.Add(ServiceEndTime.Value);
        
        if (RequiresTeardown && TeardownDuration.HasValue)
        {
            return serviceEnd.Add(TeardownDuration.Value);
        }

        return serviceEnd;
    }

    public bool ConflictsWith(EventService otherService)
    {
        if (!ServiceDate.HasValue || !otherService.ServiceDate.HasValue)
            return false;

        if (ServiceDate.Value.Date != otherService.ServiceDate.Value.Date)
            return false;

        var thisStart = GetEarliestRequiredArrival() ?? EstimatedStartDateTime;
        var thisEnd = GetLatestDeparture() ?? EstimatedEndDateTime;
        var otherStart = otherService.GetEarliestRequiredArrival() ?? otherService.EstimatedStartDateTime;
        var otherEnd = otherService.GetLatestDeparture() ?? otherService.EstimatedEndDateTime;

        if (!thisStart.HasValue || !thisEnd.HasValue || !otherStart.HasValue || !otherEnd.HasValue)
            return false;

        return !(thisEnd <= otherStart || thisStart >= otherEnd);
    }
}