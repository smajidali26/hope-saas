-- Analyze guest booking patterns and behavior
-- Returns various metrics about guest booking habits
CREATE PROCEDURE [dbo].[AnalyzeGuestBookingPatterns]
    @OrganizationId UNIQUEIDENTIFIER,
    @AnalysisPeriodDays INT = 90,
    @BookingLeadTimeAvg DECIMAL(8,2) OUTPUT,
    @StayDurationAvg DECIMAL(8,2) OUTPUT,
    @RepeatGuestRate DECIMAL(5,2) OUTPUT,
    @PeakBookingDayOfWeek NVARCHAR(20) OUTPUT,
    @PeakCheckInDayOfWeek NVARCHAR(20) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @StartDate DATE = DATEADD(DAY, -@AnalysisPeriodDays, GETUTCDATE());
    DECLARE @EndDate DATE = GETUTCDATE();
    
    -- Calculate average booking lead time
    SELECT @BookingLeadTimeAvg = AVG(CAST(DATEDIFF(DAY, r.CreatedAt, r.CheckInDate) AS DECIMAL(8,2)))
    FROM [Core].[Reservation] r
    INNER JOIN [Core].[Room] rm ON r.RoomId = rm.Id
    INNER JOIN [Core].[Hotel] h ON rm.HotelId = h.Id
    WHERE h.OrganizationId = @OrganizationId
        AND r.CreatedAt >= @StartDate
        AND r.CreatedAt <= @EndDate
        AND r.Status NOT IN (6); -- Not Cancelled
    
    -- Calculate average stay duration
    SELECT @StayDurationAvg = AVG(CAST(DATEDIFF(DAY, r.CheckInDate, r.CheckOutDate) AS DECIMAL(8,2)))
    FROM [Core].[Reservation] r
    INNER JOIN [Core].[Room] rm ON r.RoomId = rm.Id
    INNER JOIN [Core].[Hotel] h ON rm.HotelId = h.Id
    WHERE h.OrganizationId = @OrganizationId
        AND r.CheckInDate >= @StartDate
        AND r.CheckInDate <= @EndDate
        AND r.Status NOT IN (6); -- Not Cancelled
    
    -- Calculate repeat guest rate
    DECLARE @TotalGuests INT;
    DECLARE @RepeatGuests INT;
    
    SELECT @TotalGuests = COUNT(DISTINCT r.GuestId)
    FROM [Core].[Reservation] r
    INNER JOIN [Core].[Room] rm ON r.RoomId = rm.Id
    INNER JOIN [Core].[Hotel] h ON rm.HotelId = h.Id
    WHERE h.OrganizationId = @OrganizationId
        AND r.CheckInDate >= @StartDate
        AND r.CheckInDate <= @EndDate
        AND r.Status NOT IN (6); -- Not Cancelled
    
    SELECT @RepeatGuests = COUNT(DISTINCT r.GuestId)
    FROM [Core].[Reservation] r
    INNER JOIN [Core].[Room] rm ON r.RoomId = rm.Id
    INNER JOIN [Core].[Hotel] h ON rm.HotelId = h.Id
    INNER JOIN [Core].[Guest] g ON r.GuestId = g.Id
    WHERE h.OrganizationId = @OrganizationId
        AND r.CheckInDate >= @StartDate
        AND r.CheckInDate <= @EndDate
        AND r.Status NOT IN (6) -- Not Cancelled
        AND g.TotalStays > 1;
    
    SET @RepeatGuestRate = CASE 
        WHEN @TotalGuests > 0 
        THEN (CAST(@RepeatGuests AS DECIMAL(10,2)) / @TotalGuests) * 100.0
        ELSE 0.00
    END;
    
    -- Find peak booking day of week
    SELECT TOP 1 @PeakBookingDayOfWeek = DATENAME(WEEKDAY, r.CreatedAt)
    FROM [Core].[Reservation] r
    INNER JOIN [Core].[Room] rm ON r.RoomId = rm.Id
    INNER JOIN [Core].[Hotel] h ON rm.HotelId = h.Id
    WHERE h.OrganizationId = @OrganizationId
        AND r.CreatedAt >= @StartDate
        AND r.CreatedAt <= @EndDate
    GROUP BY DATENAME(WEEKDAY, r.CreatedAt)
    ORDER BY COUNT(*) DESC;
    
    -- Find peak check-in day of week
    SELECT TOP 1 @PeakCheckInDayOfWeek = DATENAME(WEEKDAY, r.CheckInDate)
    FROM [Core].[Reservation] r
    INNER JOIN [Core].[Room] rm ON r.RoomId = rm.Id
    INNER JOIN [Core].[Hotel] h ON rm.HotelId = h.Id
    WHERE h.OrganizationId = @OrganizationId
        AND r.CheckInDate >= @StartDate
        AND r.CheckInDate <= @EndDate
        AND r.Status NOT IN (6) -- Not Cancelled
    GROUP BY DATENAME(WEEKDAY, r.CheckInDate)
    ORDER BY COUNT(*) DESC;
END;
GO