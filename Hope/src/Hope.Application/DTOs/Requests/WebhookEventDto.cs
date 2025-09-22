using System.ComponentModel.DataAnnotations;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Webhook event request model
/// </summary>
public class WebhookEventDto
{
    [Required]
    public string Id { get; set; } = "";

    [Required]
    public string Type { get; set; } = "";

    [Required]
    public object Data { get; set; } = new();

    [Required]
    public DateTime Created { get; set; }

    [Required]
    public string Source { get; set; } = ""; // stripe, paypal, etc.
}