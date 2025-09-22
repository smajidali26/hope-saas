using Hope.Core.Entities;
using Hope.Core.Entities.Analytics;

namespace Hope.Application.Common.Interfaces.Domain;

/// <summary>
/// Domain service for hotel operation analytics and optimization
/// </summary>
public interface IHotelAnalyticsService
{
    /// <summary>
    /// Calculates occupancy rate for a given period
    /// </summary>
    decimal CalculateOccupancyRate(Hotel hotel, DateTime startDate, DateTime endDate);
    
    /// <summary>
    /// Calculates average daily rate (ADR)
    /// </summary>
    decimal CalculateAverageDailyRate(Hotel hotel, DateTime startDate, DateTime endDate);
    
    /// <summary>
    /// Calculates revenue per available room (RevPAR)
    /// </summary>
    decimal CalculateRevPAR(Hotel hotel, DateTime startDate, DateTime endDate);
    
    /// <summary>
    /// Identifies optimal room rates based on historical data
    /// </summary>
    Task<IEnumerable<PricingRecommendation>> OptimizeRoomRatesAsync(Hotel hotel);
}