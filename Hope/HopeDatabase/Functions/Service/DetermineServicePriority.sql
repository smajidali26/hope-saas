-- Determine service priority based on guest tier and request urgency
-- Returns priority level: 1 (Highest) to 3 (Normal)
CREATE FUNCTION [dbo].[DetermineServicePriority]
    (@GuestTier NVARCHAR(20), @IsUrgent BIT, @IsVIP BIT)
RETURNS INT
AS
BEGIN
    DECLARE @Priority INT = 3; -- Normal priority
    
    -- Highest priority for urgent VIP requests
    IF @IsUrgent = 1 AND @IsVIP = 1
        SET @Priority = 1;
    -- High priority for VIP or urgent requests
    ELSE IF @IsVIP = 1 OR @IsUrgent = 1
        SET @Priority = 2;
    -- Elevated priority for Gold/Platinum guests
    ELSE IF @GuestTier IN ('Gold', 'Platinum')
        SET @Priority = 2;
    -- Lower priority for basic requests
    ELSE
        SET @Priority = 3;
    
    RETURN @Priority;
END;
GO