using System.ComponentModel.DataAnnotations;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Create customer request for payment gateway
/// </summary>
public class CreateCustomerRequestDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = "";

    [Phone]
    public string? Phone { get; set; }

    public PaymentAddressDto? Address { get; set; }

    public Dictionary<string, string> Metadata { get; set; } = new();
}