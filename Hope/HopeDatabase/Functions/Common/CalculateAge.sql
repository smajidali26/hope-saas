-- Calculate age from birth date
-- Returns age in years, handling leap years correctly
CREATE FUNCTION [dbo].[CalculateAge](@BirthDate DATE)
RETURNS INT
AS
BEGIN
    DECLARE @Age INT;
    
    IF @BirthDate IS NULL
        RETURN NULL;
    
    SET @Age = DATEDIFF(YEAR, @BirthDate, GETUTCDATE()) - 
               CASE WHEN MONTH(@BirthDate) > MONTH(GETUTCDATE()) OR 
                         (MONTH(@BirthDate) = MONTH(GETUTCDATE()) AND DAY(@BirthDate) > DAY(GETUTCDATE()))
                    THEN 1 
                    ELSE 0 
               END;
    
    RETURN @Age;
END;
GO