-- Calculate event capacity utilization as a percentage
-- Useful for analyzing event space efficiency and planning
CREATE FUNCTION [dbo].[CalculateEventCapacityUtilization]
    (@ActualAttendees INT, @MaxCapacity INT)
RETURNS DECIMAL(5,2)
AS
BEGIN
    IF @MaxCapacity IS NULL OR @MaxCapacity = 0
        RETURN 0.00;
    
    RETURN CAST(@ActualAttendees AS DECIMAL(10,2)) / CAST(@MaxCapacity AS DECIMAL(10,2)) * 100.0;
END;
GO