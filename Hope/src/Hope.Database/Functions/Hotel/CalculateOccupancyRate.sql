-- Calculate room occupancy percentage
-- Returns occupancy rate as a percentage (0.00 to 100.00)
CREATE FUNCTION [dbo].[CalculateOccupancyRate]
    (@TotalRooms INT, @OccupiedRooms INT)
RETURNS DECIMAL(5,2)
AS
BEGIN
    IF @TotalRooms IS NULL OR @TotalRooms = 0
        RETURN 0.00;
    
    RETURN CAST(@OccupiedRooms AS DECIMAL(10,2)) / CAST(@TotalRooms AS DECIMAL(10,2)) * 100.0;
END;
GO