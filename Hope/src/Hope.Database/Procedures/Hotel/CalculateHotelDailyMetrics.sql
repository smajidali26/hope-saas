-- Calculate hotel daily performance metrics
-- Returns occupancy rate, ADR, RevPAR and total revenue
CREATE PROCEDURE [dbo].[CalculateHotelDailyMetrics]
    @HotelId UNIQUEIDENTIFIER,
    @CalculationDate DATE,
    @TotalRevenue DECIMAL(18,2) OUTPUT,
    @OccupancyRate DECIMAL(5,2) OUTPUT,
    @ADR DECIMAL(18,2) OUTPUT,
    @RevPAR DECIMAL(18,2) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @TotalRooms INT;
    DECLARE @OccupiedRooms INT;
    DECLARE @RoomRevenue DECIMAL(18,2);
    
    -- Get total rooms for the hotel
    SELECT @TotalRooms = COUNT(*)
    FROM [Core].[Room] r
    WHERE r.HotelId = @HotelId 
        AND r.IsActive = 1 
        AND r.Status NOT IN (3, 4); -- Not OutOfOrder, Maintenance
    
    -- Get occupied rooms and revenue for the specific date
    SELECT 
        @OccupiedRooms = COUNT(DISTINCT res.RoomId),
        @RoomRevenue = ISNULL(SUM(p.Amount), 0.00)
    FROM [Core].[Reservation] res
    INNER JOIN [Core].[Room] rm ON res.RoomId = rm.Id
    INNER JOIN [Core].[Payment] p ON res.Id = p.ReservationId
    WHERE rm.HotelId = @HotelId
        AND @CalculationDate >= res.CheckInDate 
        AND @CalculationDate < res.CheckOutDate
        AND res.Status IN (2, 3) -- Confirmed, CheckedIn
        AND p.Status = 3 -- Completed
        AND p.PaymentDate = @CalculationDate;
    
    -- Calculate metrics using the functions
    SET @OccupancyRate = dbo.CalculateOccupancyRate(@TotalRooms, @OccupiedRooms);
    SET @ADR = dbo.CalculateADR(@RoomRevenue, @OccupiedRooms);
    SET @RevPAR = dbo.CalculateRevPAR(@RoomRevenue, @TotalRooms, 1);
    SET @TotalRevenue = @RoomRevenue;
END;
GO