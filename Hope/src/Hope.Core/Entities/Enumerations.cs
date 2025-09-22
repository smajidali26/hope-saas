namespace Hope.Core.Entities;

public enum RoomStatus
{
    Available = 1,
    Occupied = 2,
    OutOfOrder = 3,
    Maintenance = 4,
    Dirty = 5
}

public enum RoomCondition
{
    Excellent,
    Good,
    Fair,
    Poor,
    NeedsRenovation
}

public enum ReservationStatus
{
    Pending,
    Confirmed,
    CheckedIn,
    CheckedOut,
    Cancelled,
    NoShow
}

public enum GuestType
{
    Individual,
    Corporate,
    Group,
    VIP
}

public enum Gender
{
    Male,
    Female,
    Other,
    PreferNotToSay
}

public enum LoyaltyLevel
{
    Standard,
    Bronze,
    Silver,
    Gold,
    Platinum
}

public enum StaffRole
{
    Manager,
    Receptionist,
    Housekeeper,
    Maintenance,
    Security,
    Concierge
}

public enum PaymentType
{
    Deposit = 1,
    FullPayment = 2,
    PartialPayment = 3,
    Refund = 4
}

public enum PaymentMethod
{
    Cash = 1,
    CreditCard = 2,
    DebitCard = 3,
    BankTransfer = 4,
    DigitalWallet = 5,
    Check = 6,
    Other = 7
}

public enum PaymentStatus
{
    Pending = 1,
    Completed = 2,
    Failed = 3,
    Cancelled = 4,
    Refunded = 5
}

public enum ServiceCategory
{
    Dining = 1,
    Recreation = 2,
    Business = 3,
    Transportation = 4,
    Wellness = 5,
    Entertainment = 6,
    Concierge = 7,
    Other = 8
}

public enum ServiceOrderStatus
{
    Pending,
    InProgress,
    Completed,
    Cancelled
}

public enum MaintenanceRequestType
{
    Plumbing,
    Electrical,
    HVAC,
    Carpentry,
    Painting,
    Cleaning,
    Appliance,
    Safety,
    Security,
    General,
    Preventive,
    Emergency
}

public enum MaintenancePriority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4,
    Emergency = 5
}

public enum MaintenanceStatus
{
    Reported = 1,
    Assigned = 2,
    InProgress = 3,
    Completed = 4,
    OnHold = 5,
    Cancelled = 6,
    RequiresApproval = 7
}

public enum ShiftType
{
    Morning,
    Afternoon,
    Evening,
    Night
}

public enum EventType
{
    Conference,
    Meeting,
    Wedding,
    Corporate,
    Social,
    Training,
    Workshop,
    Seminar,
    Exhibition,
    Gala,
    Reception,
    Banquet,
    Other
}

public enum EventStatus
{
    Planned,
    Confirmed,
    InProgress,
    Completed,
    Cancelled,
    Postponed,
    OnHold
}

public enum EventSpaceType
{
    ConferenceRoom,
    BallRoom,
    MeetingRoom,
    Banquet,
    Outdoor,
    Theater,
    Auditorium,
    Boardroom,
    ClassRoom,
    ExhibitionHall,
    Terrace,
    Garden,
    PrivateDiningRoom,
    Other
}

public enum EventServiceCategory
{
    Catering,
    AudioVisual,
    Decoration,
    Entertainment,
    Photography,
    Videography,
    Floral,
    Security,
    Valet,
    Transportation,
    Cleaning,
    Setup,
    Teardown,
    Technical,
    Other
}

public enum AttendeeStatus
{
    Invited,
    Confirmed,
    Attended,
    NoShow,
    Cancelled,
    Waitlisted,
    Declined
}

public enum EventEquipmentStatus
{
    Reserved,
    Delivered,
    Setup,
    InUse,
    TeardownComplete,
    PickedUp,
    Returned,
    Damaged,
    Lost
}

public enum EventServiceStatus
{
    Pending,
    Confirmed,
    InProgress,
    Completed,
    Cancelled,
    OnHold
}

public enum UnavailabilityType
{
    Maintenance,
    Renovation,
    PrivateEvent,
    StaffTraining,
    Emergency,
    HolidayShutdown,
    Other
}

public enum FeedbackSentiment
{
    Positive,
    Neutral,
    Negative
}

public enum AlertType
{
    Information,
    Warning,
    Critical,
    Success
}

public enum AlertSeverity
{
    Low,
    Medium,
    High,
    Critical
}

public enum InventoryTransactionType
{
    StockIn,
    StockOut,
    Adjustment,
    Transfer,
    Damaged,
    Expired,
    Returned
}