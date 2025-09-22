using Hope.Core.Entities;

namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for hotel data
/// </summary>
public class HotelResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int? StarRating { get; set; } // Changed from int to int? to match nullable property
    public DateTime CreatedAt { get; set; }

    public static HotelResponseDto FromEntity(Hotel hotel)
    {
        return new HotelResponseDto
        {
            Id = hotel.Id,
            Name = hotel.Name,
            Address = hotel.Address,
            City = hotel.City,
            Country = hotel.Country,
            PhoneNumber = hotel.Phone, // Use Phone property from entity
            Email = hotel.Email,
            StarRating = hotel.StarRating, // Now correctly handles nullable int
            CreatedAt = hotel.CreatedAt
        };
    }
}