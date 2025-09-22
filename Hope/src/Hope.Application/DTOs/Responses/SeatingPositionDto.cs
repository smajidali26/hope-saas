namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for seating positions
/// </summary>
public class SeatingPositionDto
{
    public int TableNumber { get; set; }
    public int SeatNumber { get; set; }
    public string Position { get; set; } = string.Empty; // Head table, back row, etc.
}