namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Card details response model
/// </summary>
public class CardDetailsResponseDto
{
    public string Brand { get; set; } = "";
    public string Last4 { get; set; } = "";
    public int ExpMonth { get; set; }
    public int ExpYear { get; set; }
    public string? Country { get; set; }
}