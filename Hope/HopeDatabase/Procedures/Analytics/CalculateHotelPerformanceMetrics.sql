-- Calculate comprehensive hotel performance metrics for a date range
-- Returns occupancy, revenue, cancellation rates and other KPIs
CREATE PROCEDURE [dbo].[CalculateHotelPerformanceMetrics]
    @HotelId UNIQUEIDENTIFIER,
    @StartDate DATE,
    @EndDate DATE,
    @TotalRevenue DECIMAL(18,2) OUTPUT,
    @AverageOccupancyRate DECIMAL(5,2) OUTPUT,
    @AverageADR DECIMAL(18,2) OUTPUT,
    @AverageRevPAR DECIMAL(18,2) OUTPUT,
    @TotalReservations INT OUTPUT,
    @TotalCancellations INT OUTPUT,
    @CancellationRate DECIMAL(5,2) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @DayCount INT = DATEDIFF(DAY, @StartDate, @EndDate) + 1;
    DECLARE @TotalRooms INT;
    
    -- Get total rooms for the hotel
    SELECT @TotalRooms = COUNT(*)
    FROM [Core].[Room] r
    WHERE r.HotelId = @HotelId 
        AND r.IsActive = 1;
    
    -- Calculate total revenue
    SELECT @TotalRevenue = ISNULL(SUM(p.Amount), 0.00)
    FROM [Core].[Reservation] res
    INNER JOIN [Core].[Room] rm ON res.RoomId = rm.Id
    INNER JOIN [Core].[Payment] p ON res.Id = p.ReservationId
    WHERE rm.HotelId = @HotelId
        AND p.PaymentDate >= @StartDate 
        AND p.PaymentDate <= @EndDate
        AND p.Status = 3; -- Completed
    
    -- Calculate reservation metrics
    SELECT 
        @TotalReservations = COUNT(*),
        @TotalCancellations = SUM(CASE WHEN res.Status = 6 THEN 1 ELSE 0 END) -- Cancelled
    FROM [Core].[Reservation] res
    INNER JOIN [Core].[Room] rm ON res.RoomId = rm.Id
    WHERE rm.HotelId = @HotelId
        AND res.CreatedAt >= @StartDate 
        AND res.CreatedAt <= @EndDate;
    
    -- Calculate cancellation rate
    SET @CancellationRate = CASE 
        WHEN @TotalReservations > 0 
        THEN (CAST(@TotalCancellations AS DECIMAL(10,2)) / @TotalReservations) * 100.0
        ELSE 0.00
    END;
    
    -- Calculate average occupancy rate
    DECLARE @TotalRoomNights INT = @TotalRooms * @DayCount;
    DECLARE @OccupiedRoomNights INT;
    
    SELECT @OccupiedRoomNights = COUNT(*)
    FROM [Core].[Reservation] res
    INNER JOIN [Core].[Room] rm ON res.RoomId = rm.Id
    CROSS APPLY (
        SELECT 
            CASE 
                WHEN res.CheckInDate > @EndDate OR res.CheckOutDate <= @StartDate THEN 0
                ELSE DATEDIFF(DAY, 
                    CASE WHEN res.CheckInDate < @StartDate THEN @StartDate ELSE res.CheckInDate END,
                    CASE WHEN res.CheckOutDate > DATEADD(DAY, 1, @EndDate) THEN DATEADD(DAY, 1, @EndDate) ELSE res.CheckOutDate END
                )
            END AS NightCount
    ) AS nights
    WHERE rm.HotelId = @HotelId
        AND res.Status IN (2, 3, 4) -- Confirmed, CheckedIn, CheckedOut
        AND nights.NightCount > 0;
    
    SET @AverageOccupancyRate = dbo.CalculateOccupancyRate(@TotalRoomNights, @OccupiedRoomNights);
    
    -- Calculate average ADR and RevPAR
    SET @AverageADR = dbo.CalculateADR(@TotalRevenue, @OccupiedRoomNights);
    SET @AverageRevPAR = dbo.CalculateRevPAR(@TotalRevenue, @TotalRooms, @DayCount);
END;
GO