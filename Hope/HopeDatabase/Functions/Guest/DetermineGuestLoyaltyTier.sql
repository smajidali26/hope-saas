-- Determine guest loyalty tier based on stays, spending, and tenure
-- Returns: Bronze, Silver, Gold, or Platinum
CREATE FUNCTION [dbo].[DetermineGuestLoyaltyTier]
    (@TotalStays INT, @TotalSpent DECIMAL(18,2), @YearsSinceFirstStay INT)
RETURNS NVARCHAR(20)
AS
BEGIN
    DECLARE @Tier NVARCHAR(20) = 'Bronze';
    
    -- Determine tier based on combined criteria
    IF @TotalStays >= 50 AND @TotalSpent >= 50000 AND @YearsSinceFirstStay >= 3
        SET @Tier = 'Platinum';
    ELSE IF @TotalStays >= 25 AND @TotalSpent >= 25000 AND @YearsSinceFirstStay >= 2
        SET @Tier = 'Gold';
    ELSE IF @TotalStays >= 10 AND @TotalSpent >= 10000 AND @YearsSinceFirstStay >= 1
        SET @Tier = 'Silver';
    
    RETURN @Tier;
END;
GO