using Hope.Core.Entities;

namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for seating arrangements
/// </summary>
public class SeatingArrangementDto
{
    public Dictionary<int, List<EventAttendeeDto>> TableAssignments { get; set; } = new();
    public Dictionary<Guid, SeatingPositionDto> AttendeePositions { get; set; } = new();
    public List<string> SpecialArrangements { get; set; } = new();
}