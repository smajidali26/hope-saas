-- Master procedure to set up all template data for a hotel
CREATE PROCEDURE [dbo].[SetupHotelTemplateData]
    @HotelId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Set up template room types
        EXEC [dbo].[SetupHotelTemplateRoomTypes] @HotelId;
        
        -- Set up template departments
        EXEC [dbo].[SetupHotelTemplateDepartments] @HotelId;
        
        -- Set up template services
        EXEC [dbo].[SetupHotelTemplateServices] @HotelId;
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();
        
        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH;
END;
GO