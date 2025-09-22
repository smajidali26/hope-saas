using System.ComponentModel.DataAnnotations;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Payment request model for processing one-time payments
/// </summary>
public class PaymentRequestDto
{
    [Required]
    public string CustomerId { get; set; } = "";

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = "USD";

    [Required]
    public string PaymentMethodId { get; set; } = "";

    [StringLength(500)]
    public string Description { get; set; } = "";

    public Dictionary<string, string> Metadata { get; set; } = new();
}