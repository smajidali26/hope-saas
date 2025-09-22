namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Card details for payment operations
/// </summary>
public class CardDetailsDto
{
    public string Brand { get; set; } = "";
    public string Last4 { get; set; } = "";
    public int ExpMonth { get; set; }
    public int ExpYear { get; set; }
    public string? Country { get; set; }
}