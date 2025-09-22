using System.ComponentModel.DataAnnotations;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for creating payment method
/// </summary>
public class CreatePaymentMethodRequestDto
{
    [Required]
    public string PaymentMethodId { get; set; } = string.Empty;

    public bool SetAsDefault { get; set; } = true;
}