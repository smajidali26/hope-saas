namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for trial status
/// </summary>
public class TrialStatusResponseDto
{
    /// <summary>
    /// Whether the trial is currently active
    /// </summary>
    public bool IsTrialActive { get; set; }

    /// <summary>
    /// Trial end date (UTC)
    /// </summary>
    public DateTime? TrialEndDate { get; set; }

    /// <summary>
    /// Number of days remaining in trial
    /// </summary>
    public int? DaysRemaining { get; set; }

    /// <summary>
    /// Trial start date (UTC)
    /// </summary>
    public DateTime? TrialStartDate { get; set; }

    /// <summary>
    /// Whether the trial has expired
    /// </summary>
    public bool IsTrialExpired { get; set; }

    /// <summary>
    /// Trial duration in days
    /// </summary>
    public int? TrialDurationDays { get; set; }

    /// <summary>
    /// Percentage of trial period completed (0-100)
    /// </summary>
    public double? TrialProgressPercentage { get; set; }

    /// <summary>
    /// Warning message if trial is ending soon
    /// </summary>
    public string? WarningMessage { get; set; }

    /// <summary>
    /// Action required to continue service after trial
    /// </summary>
    public string? ActionRequired { get; set; }
}