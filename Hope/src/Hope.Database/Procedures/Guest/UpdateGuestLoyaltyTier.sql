-- Update guest loyalty tier based on stay history and spending
-- Calculates and updates the guest's loyalty tier
CREATE PROCEDURE [dbo].[UpdateGuestLoyaltyTier]
    @GuestId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @TotalStays INT;
    DECLARE @TotalSpent DECIMAL(18,2);
    DECLARE @YearsSinceFirst INT;
    DECLARE @NewTier NVARCHAR(20);
    DECLARE @FirstStayDate DATE;
    
    -- Calculate guest statistics
    SELECT 
        @TotalStays = COUNT(*),
        @TotalSpent = ISNULL(SUM(p.Amount), 0.00),
        @FirstStayDate = MIN(r.CheckInDate)
    FROM [Core].[Reservation] r
    INNER JOIN [Core].[Payment] p ON r.Id = p.ReservationId
    WHERE r.GuestId = @GuestId
        AND r.Status IN (4, 5) -- Completed, CheckedOut
        AND p.Status = 3; -- Completed
    
    -- Calculate years since first stay
    SET @YearsSinceFirst = ISNULL(DATEDIFF(YEAR, @FirstStayDate, GETUTCDATE()), 0);
    
    -- Determine new tier
    SET @NewTier = dbo.DetermineGuestLoyaltyTier(@TotalStays, @TotalSpent, @YearsSinceFirst);
    
    -- Update guest record
    UPDATE [Core].[Guest]
    SET 
        LoyaltyLevel = @NewTier,
        TotalStays = @TotalStays,
        TotalSpent = @TotalSpent,
        UpdatedAt = GETUTCDATE()
    WHERE Id = @GuestId;
END;
GO