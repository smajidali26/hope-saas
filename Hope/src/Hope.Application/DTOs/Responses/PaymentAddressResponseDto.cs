namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Payment address response model
/// </summary>
public class PaymentAddressResponseDto
{
    public string Line1 { get; set; } = "";
    public string? Line2 { get; set; }
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string Country { get; set; } = "";
}