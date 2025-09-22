namespace Hope.Core.Entities.SaaS;

/// <summary>
/// Enumeration for billing periods
/// </summary>
public enum BillingPeriod
{
    Monthly = 1,
    Quarterly = 3,
    SemiAnnually = 6,
    Annually = 12
}

/// <summary>
/// Enumeration for subscription status
/// </summary>
public enum SubscriptionStatus
{
    Pending,
    Trial,
    Active,
    PastDue,
    Cancelled,
    Suspended,
    Expired
}

/// <summary>
/// Enumeration for organization status
/// </summary>
public enum OrganizationStatus
{
    Active,
    Inactive,
    Suspended,
    PendingActivation,
    Deleted
}

/// <summary>
/// Enumeration for user status (values match database constraints)
/// </summary>
public enum UserStatus
{
    Inactive = 0,
    Active = 1,
    Suspended = 2,
    Pending = 3
}

/// <summary>
/// Enumeration for invoice status
/// </summary>
public enum InvoiceStatus
{
    Draft,
    Pending,
    Paid,
    Overdue,
    Cancelled,
    Refunded
}