-- Mask sensitive data for logging and display purposes
-- Supports EMAIL, PHONE, CREDIT_CARD, and PASSPORT masking types
CREATE FUNCTION [dbo].[MaskSensitiveData](@Data NVARCHAR(500), @MaskType NVARCHAR(20))
RETURNS NVARCHAR(500)
AS
BEGIN
    DECLARE @MaskedData NVARCHAR(500);
    
    SET @MaskedData = CASE @MaskType
        WHEN 'EMAIL' THEN 
            CASE WHEN CHARINDEX('@', @Data) > 0
                 THEN LEFT(@Data, 2) + REPLICATE('*', CHARINDEX('@', @Data) - 3) + SUBSTRING(@Data, CHARINDEX('@', @Data), LEN(@Data))
                 ELSE @Data
            END
        WHEN 'PHONE' THEN 
            CASE WHEN LEN(@Data) >= 10
                 THEN LEFT(@Data, 3) + REPLICATE('*', LEN(@Data) - 6) + RIGHT(@Data, 3)
                 ELSE @Data
            END
        WHEN 'CREDIT_CARD' THEN 
            CASE WHEN LEN(@Data) >= 12
                 THEN LEFT(@Data, 4) + REPLICATE('*', LEN(@Data) - 8) + RIGHT(@Data, 4)
                 ELSE @Data
            END
        WHEN 'PASSPORT' THEN 
            CASE WHEN LEN(@Data) >= 6
                 THEN LEFT(@Data, 2) + REPLICATE('*', LEN(@Data) - 4) + RIGHT(@Data, 2)
                 ELSE @Data
            END
        ELSE @Data
    END;
    
    RETURN @MaskedData;
END;
GO