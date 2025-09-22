using Hope.Core.Entities.SaaS;

namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for organization data
/// </summary>
public class OrganizationResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string TimeZone { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? TrialEndDate { get; set; }
    public bool IsTrialActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Address Information
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;

    // Branding
    public string LogoUrl { get; set; } = string.Empty;

    // Subscription Information
    public Guid? CurrentSubscriptionId { get; set; }
    public string? SubscriptionStatus { get; set; }
    public string? SubscriptionPlan { get; set; }

    // Statistics
    public int TotalUsers { get; set; }
    public int TotalHotels { get; set; }
    public int ActiveUsers { get; set; }

    public static OrganizationResponseDto FromEntity(Organization organization)
    {
        return new OrganizationResponseDto
        {
            Id = organization.Id,
            Name = organization.Name,
            DisplayName = organization.DisplayName,
            Description = organization.Description,
            ContactEmail = organization.ContactEmail,
            ContactPhone = organization.ContactPhone,
            Website = organization.Website,
            TimeZone = organization.TimeZone,
            Currency = organization.Currency,
            Language = organization.Language,
            Status = organization.Status.ToString(),
            TrialEndDate = organization.TrialEndDate,
            IsTrialActive = organization.IsTrialActive,
            CreatedAt = organization.CreatedAt,
            UpdatedAt = organization.UpdatedAt,
            Address = organization.Address,
            City = organization.City,
            State = organization.State,
            Country = organization.Country,
            PostalCode = organization.PostalCode,
            LogoUrl = organization.LogoUrl,
            CurrentSubscriptionId = organization.SubscriptionId,
            SubscriptionStatus = organization.CurrentSubscription?.Status.ToString(),
            SubscriptionPlan = organization.CurrentSubscription?.SubscriptionPlan?.Name,
            TotalUsers = organization.Users?.Count ?? 0,
            TotalHotels = organization.Hotels?.Count ?? 0,
            ActiveUsers = organization.Users?.Count(u => u.Status == UserStatus.Active) ?? 0
        };
    }

    /// <summary>
    /// Create a simplified version for public API responses
    /// </summary>
    public static OrganizationResponseDto FromEntitySimplified(Organization organization)
    {
        return new OrganizationResponseDto
        {
            Id = organization.Id,
            Name = organization.Name,
            DisplayName = organization.DisplayName,
            Description = organization.Description,
            TimeZone = organization.TimeZone,
            Currency = organization.Currency,
            Language = organization.Language,
            Status = organization.Status.ToString(),
            CreatedAt = organization.CreatedAt
        };
    }
}