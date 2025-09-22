-- Calculate days between two dates
-- Returns the number of days between start and end date
CREATE FUNCTION [dbo].[CalculateDaysBetween](@StartDate DATE, @EndDate DATE)
RETURNS INT
AS
BEGIN
    IF @StartDate IS NULL OR @EndDate IS NULL
        RETURN 0;
    
    RETURN DATEDIFF(DAY, @StartDate, @EndDate);
END;
GO