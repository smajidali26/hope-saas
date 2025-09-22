using Hope.Core.Entities;
using Hope.Core.Entities.Analytics;

namespace Hope.Application.Common.Interfaces.Domain;

/// <summary>
/// Domain service for complex pricing calculations and revenue optimization
/// </summary>
public interface IPricingService
{
    /// <summary>
    /// Calculates room price based on demand, seasonality, and competition
    /// </summary>
    decimal CalculateRoomPrice(Room room, DateTime checkIn, DateTime checkOut);
    
    /// <summary>
    /// Calculates dynamic pricing based on current occupancy and demand
    /// </summary>
    decimal CalculateDynamicPrice(Room room, DateTime checkIn, DateTime checkOut, decimal basePrice);
    
    /// <summary>
    /// Generates AI-powered pricing recommendations
    /// </summary>
    Task<PricingRecommendation> GeneratePricingRecommendationAsync(Hotel hotel, DateTime startDate, DateTime endDate);
    
    /// <summary>
    /// Calculates total revenue for a reservation including taxes and fees
    /// </summary>
    decimal CalculateTotalRevenue(Room room, DateTime checkIn, DateTime checkOut, IEnumerable<ServiceOrder> services);
}