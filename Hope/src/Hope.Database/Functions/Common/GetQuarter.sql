-- Get financial quarter from date
-- Returns 1, 2, 3, or 4 representing the quarter
CREATE FUNCTION [dbo].[GetQuarter](@Date DATE)
RETURNS INT
AS
BEGIN
    RETURN CASE 
        WHEN MONTH(@Date) IN (1, 2, 3) THEN 1
        WHEN MONTH(@Date) IN (4, 5, 6) THEN 2
        WHEN MONTH(@Date) IN (7, 8, 9) THEN 3
        ELSE 4
    END;
END;
GO