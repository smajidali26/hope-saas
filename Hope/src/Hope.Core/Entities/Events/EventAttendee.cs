using Hope.Core.Common;

namespace Hope.Core.Entities.Events;

/// <summary>
/// Event attendee entity for managing event guest lists with enhanced functionality
/// </summary>
public class EventAttendee : AuditableEntity
{
    public Guid EventId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public AttendeeStatus Status { get; set; }
    public DateTime? InvitedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public DateTime? CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public string DietaryRestrictions { get; set; } = string.Empty;
    public string SpecialNeeds { get; set; } = string.Empty;
    public string BadgeName { get; set; } = string.Empty;
    public string BadgeTitle { get; set; } = string.Empty;
    public bool RequiresAccommodation { get; set; }
    public string AccommodationRequests { get; set; } = string.Empty;
    public bool IsVip { get; set; }
    public bool IsKeynoteSpeaker { get; set; }
    public bool IsSpeaker { get; set; } // Add this for backward compatibility
    public bool IsPanelist { get; set; }
    public string SessionsAttending { get; set; } = string.Empty; // JSON array of session IDs
    public string Notes { get; set; } = string.Empty;
    public string RegistrationSource { get; set; } = string.Empty;
    public decimal RegistrationFee { get; set; }
    public bool RegistrationFeePaid { get; set; }
    public DateTime? RegistrationFeePaidAt { get; set; }
    public string PaymentReference { get; set; } = string.Empty;
    public string QrCode { get; set; } = string.Empty;
    public int? TableNumber { get; set; }
    public int? SeatNumber { get; set; }
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public bool HasSignedWaiver { get; set; }
    public DateTime? WaiverSignedAt { get; set; }
    public string CustomFields { get; set; } = string.Empty; // JSON for additional custom fields
    
    // Navigation properties
    public Event Event { get; set; } = null!;

    // Computed properties
    public string FullName => $"{FirstName} {LastName}".Trim();
    public bool IsCheckedIn => CheckInTime.HasValue && !CheckOutTime.HasValue;
    public bool HasCompletedAttendance => CheckInTime.HasValue && CheckOutTime.HasValue;
    public TimeSpan? AttendanceDuration => CheckInTime.HasValue && CheckOutTime.HasValue ? CheckOutTime - CheckInTime : null;

    // Business logic methods
    public void Invite()
    {
        if (Status != AttendeeStatus.Invited)
        {
            Status = AttendeeStatus.Invited;
            InvitedAt = DateTime.UtcNow;
        }
    }

    public void Confirm()
    {
        if (Status == AttendeeStatus.Invited)
        {
            Status = AttendeeStatus.Confirmed;
            ConfirmedAt = DateTime.UtcNow;
        }
    }

    public void CheckIn()
    {
        if (Status == AttendeeStatus.Confirmed && !CheckInTime.HasValue)
        {
            CheckInTime = DateTime.UtcNow;
            Status = AttendeeStatus.Attended;
        }
    }

    public void CheckOut()
    {
        if (CheckInTime.HasValue && !CheckOutTime.HasValue)
        {
            CheckOutTime = DateTime.UtcNow;
        }
    }

    public void Cancel()
    {
        if (Status != AttendeeStatus.Attended)
        {
            Status = AttendeeStatus.Cancelled;
        }
    }

    public void MarkAsNoShow()
    {
        if (Status == AttendeeStatus.Confirmed)
        {
            Status = AttendeeStatus.NoShow;
        }
    }

    public void ProcessRegistrationPayment(decimal amount, string paymentReference)
    {
        if (amount >= RegistrationFee)
        {
            RegistrationFeePaid = true;
            RegistrationFeePaidAt = DateTime.UtcNow;
            PaymentReference = paymentReference;
        }
    }

    public void AssignSeating(int? tableNumber, int? seatNumber)
    {
        TableNumber = tableNumber;
        SeatNumber = seatNumber;
    }

    public void GenerateQrCode()
    {
        QrCode = $"EVENT:{Event.Id}:ATTENDEE:{Id}:{DateTime.UtcNow.Ticks}";
    }

    public bool CanCheckIn()
    {
        return Status == AttendeeStatus.Confirmed && 
               RegistrationFeePaid && 
               (!Event.RequiresSecurityClearance || HasSignedWaiver);
    }
}