-- Format currency amounts with appropriate symbols
-- Supports USD, EUR, GBP and falls back to currency code prefix
CREATE FUNCTION [dbo].[FormatCurrency](@Amount DECIMAL(18,2), @CurrencyCode NVARCHAR(3))
RETURNS NVARCHAR(50)
AS
BEGIN
    DECLARE @FormattedAmount NVARCHAR(50);
    
    SET @FormattedAmount = CASE @CurrencyCode
        WHEN 'USD' THEN '$' + FORMAT(@Amount, 'N2')
        WHEN 'EUR' THEN '€' + FORMAT(@Amount, 'N2')
        WHEN 'GBP' THEN '£' + FORMAT(@Amount, 'N2')
        ELSE @CurrencyCode + ' ' + FORMAT(@Amount, 'N2')
    END;
    
    RETURN @FormattedAmount;
END;
GO