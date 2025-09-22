namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Customer result response model
/// </summary>
public class CustomerResultDto
{
    public bool Success { get; set; }
    public string CustomerId { get; set; } = "";
    public string Email { get; set; } = "";
    public string Name { get; set; } = "";
    public string? ErrorMessage { get; set; }
}