namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for setup and teardown time requirements
/// </summary>
public class SetupTeardownTimeRequirementsDto
{
    public TimeSpan RecommendedSetupTime { get; set; }
    public TimeSpan RecommendedTeardownTime { get; set; }
    public List<string> SetupTasks { get; set; } = new();
    public List<string> TeardownTasks { get; set; } = new();
    public int RequiredStaffCount { get; set; }
}