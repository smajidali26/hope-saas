-- Validate email address format
-- Returns 1 if email format is valid, 0 if invalid
CREATE FUNCTION [dbo].[IsValidEmail](@Email NVARCHAR(320))
RETURNS BIT
AS
BEGIN
    IF @Email IS NULL OR LEN(@Email) = 0
        RETURN 0;
    
    IF @Email LIKE '%@%.%' 
       AND @Email NOT LIKE '%@%@%' 
       AND @Email NOT LIKE '%.@%' 
       AND @Email NOT LIKE '%@.%'
       AND LEN(@Email) >= 5
        RETURN 1;
    
    RETURN 0;
END;
GO