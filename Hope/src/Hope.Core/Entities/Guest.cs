using Hope.Core.Common;

namespace Hope.Core.Entities;

/// <summary>
/// Guest entity representing hotel customers
/// </summary>
public class Guest : TenantAuditableEntity, IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();
    
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public Gender? Gender { get; set; }
    public string? Nationality { get; set; }
    public string? PassportNumber { get; set; }
    public string? IdentificationNumber { get; set; }
    public string? IdentificationType { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? PostalCode { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public LoyaltyLevel LoyaltyLevel { get; set; } = LoyaltyLevel.Standard;
    public int LoyaltyPoints { get; set; } = 0;
    public int TotalStays { get; set; } = 0;
    public decimal TotalSpent { get; set; } = 0;
    public DateTime? LastStayDate { get; set; }
    public string PreferredLanguage { get; set; } = "en-US";
    public string? Notes { get; set; }
    public bool IsVIP { get; set; } = false;
    public bool IsBlacklisted { get; set; } = false;
    public string? BlacklistReason { get; set; }
    public bool MarketingConsent { get; set; } = true;
    public string? CommunicationPreferences { get; set; }
    
    // Compatibility properties for legacy code
    public string? PhoneNumber 
    { 
        get => Phone; 
        set => Phone = value; 
    }
    
    public GuestType Type => IsVIP ? GuestType.VIP : GuestType.Individual;
    
    public bool IsVip 
    { 
        get => IsVIP; 
        set => IsVIP = value; 
    }
    
    // Navigation properties
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<GuestPreference> Preferences { get; set; } = new List<GuestPreference>();

    // IAggregateRoot implementation
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    
    public void AddDomainEvent(IDomainEvent eventItem)
    {
        _domainEvents.Add(eventItem);
    }
    
    public void RemoveDomainEvent(IDomainEvent eventItem)
    {
        _domainEvents.Remove(eventItem);
    }
    
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}