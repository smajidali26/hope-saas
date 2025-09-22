-- Calculate Revenue Per Available Room (RevPAR)
-- Key hotel performance metric used in hospitality industry
CREATE FUNCTION [dbo].[CalculateRevPAR]
    (@TotalRevenue DECIMAL(18,2), @AvailableRooms INT, @Days INT)
RETURNS DECIMAL(18,2)
AS
BEGIN
    IF @AvailableRooms IS NULL OR @AvailableRooms = 0 OR @Days IS NULL OR @Days = 0
        RETURN 0.00;
    
    RETURN @TotalRevenue / (@AvailableRooms * @Days);
END;
GO