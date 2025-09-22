namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Invoice result response model
/// </summary>
public class InvoiceResultDto
{
    public bool Success { get; set; }
    public string InvoiceId { get; set; } = "";
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime DueDate { get; set; }
    public string? DownloadUrl { get; set; }
    public string? ErrorMessage { get; set; }
}