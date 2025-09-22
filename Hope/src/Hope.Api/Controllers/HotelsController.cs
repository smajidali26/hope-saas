using Hope.Application.DTOs.Responses;
using Hope.Application.DTOs.Requests;
using Hope.Application.Common.Interfaces.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Hope.Api.Controllers;

/// <summary>
/// API controller for hotel management
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HotelsController : ControllerBase
{
    private readonly IHotelService _hotelService;
    private readonly ILogger<HotelsController> _logger;

    /// <summary>
    /// Initializes a new instance of the HotelsController
    /// </summary>
    /// <param name="hotelService">Hotel service</param>
    /// <param name="logger">Logger</param>
    public HotelsController(IHotelService hotelService, ILogger<HotelsController> logger)
    {
        _hotelService = hotelService;
        _logger = logger;
    }

    /// <summary>
    /// Get all hotels for the current organization
    /// </summary>
    /// <param name="request">Pagination request</param>
    /// <returns>Paginated list of hotels</returns>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<HotelResponseDto>>> GetHotels([FromQuery] PaginationRequestDto request)
    {
        try
        {
            var hotels = await _hotelService.GetAllAsync();
            var hotelDtos = hotels.Select(HotelResponseDto.FromEntity);
            
            // Apply pagination (in real implementation, this would be done at the database level)
            var paginatedHotels = hotelDtos
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize);
            
            return Ok(new PaginatedResponse<HotelResponseDto>
            {
                Data = paginatedHotels,
                TotalCount = hotelDtos.Count(),
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving hotels");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get hotel by ID
    /// </summary>
    /// <param name="id">Hotel ID</param>
    /// <returns>Hotel information</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<HotelResponseDto>> GetHotel(Guid id)
    {
        try
        {
            var hotel = await _hotelService.GetByIdAsync(id);
            if (hotel == null)
                return NotFound("Hotel not found");

            return Ok(HotelResponseDto.FromEntity(hotel));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving hotel {HotelId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Create a new hotel
    /// </summary>
    /// <param name="request">Hotel creation request</param>
    /// <returns>Created hotel information</returns>
    [HttpPost]
    public async Task<ActionResult<HotelResponseDto>> CreateHotel([FromBody] CreateHotelRequestDto request)
    {
        try
        {
            var hotel = new Hope.Core.Entities.Hotel
            {
                Name = request.Name,
                Address = request.Address,
                City = request.City,
                Country = request.Country,
                Phone = request.Phone,
                Email = request.Email,
                StarRating = request.StarRating
            };

            var createdHotel = await _hotelService.CreateAsync(hotel);
            return CreatedAtAction(nameof(GetHotel), new { id = createdHotel.Id }, HotelResponseDto.FromEntity(createdHotel));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating hotel");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Update hotel information
    /// </summary>
    /// <param name="id">Hotel ID</param>
    /// <param name="request">Hotel update request</param>
    /// <returns>Updated hotel information</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<HotelResponseDto>> UpdateHotel(Guid id, [FromBody] CreateHotelRequestDto request)
    {
        try
        {
            var hotel = await _hotelService.GetByIdAsync(id);
            if (hotel == null)
                return NotFound("Hotel not found");

            hotel.Name = request.Name;
            hotel.Address = request.Address;
            hotel.City = request.City;
            hotel.Country = request.Country;
            hotel.Phone = request.Phone;
            hotel.Email = request.Email;
            hotel.StarRating = request.StarRating;

            var updatedHotel = await _hotelService.UpdateAsync(hotel);
            return Ok(HotelResponseDto.FromEntity(updatedHotel));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating hotel {HotelId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Delete hotel
    /// </summary>
    /// <param name="id">Hotel ID</param>
    /// <returns>No content result</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteHotel(Guid id)
    {
        try
        {
            await _hotelService.DeleteAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting hotel {HotelId}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}