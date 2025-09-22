-- Calculate Average Daily Rate (ADR)
-- Key hotel performance metric representing average revenue per occupied room
CREATE FUNCTION [dbo].[CalculateADR]
    (@RoomRevenue DECIMAL(18,2), @RoomsSold INT)
RETURNS DECIMAL(18,2)
AS
BEGIN
    IF @RoomsSold IS NULL OR @RoomsSold = 0
        RETURN 0.00;
    
    RETURN @RoomRevenue / @RoomsSold;
END;
GO