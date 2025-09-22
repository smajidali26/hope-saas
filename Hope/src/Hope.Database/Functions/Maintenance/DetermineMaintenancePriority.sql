-- Determine maintenance priority based on issue type and business impact
-- Returns priority level: 1 (Emergency) to 3 (Normal)
CREATE FUNCTION [dbo].[DetermineMaintenancePriority]
    (@IssueType NVARCHAR(50), @AffectsGuestExperience BIT, @SafetyIssue BIT, @RevenueImpact DECIMAL(18,2))
RETURNS INT
AS
BEGIN
    DECLARE @Priority INT = 3; -- Normal priority
    
    -- Emergency/safety issues get highest priority
    IF @SafetyIssue = 1
        SET @Priority = 1;
    -- High revenue impact or guest experience issues
    ELSE IF @AffectsGuestExperience = 1 OR @RevenueImpact > 1000.00
        SET @Priority = 2;
    -- Critical systems (HVAC, electrical, plumbing) get elevated priority
    ELSE IF @IssueType IN ('HVAC', 'Electrical', 'Plumbing', 'Security', 'Fire Safety')
        SET @Priority = 2;
    -- Cosmetic or minor issues get normal priority
    ELSE
        SET @Priority = 3;
    
    RETURN @Priority;
END;
GO