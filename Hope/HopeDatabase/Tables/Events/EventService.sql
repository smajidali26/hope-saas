-- EventService table - Services provided for events
CREATE TABLE [Events].[EventService] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [EventId] UNIQUEIDENTIFIER NOT NULL,
    [ServiceType] NVARCHAR(50) NOT NULL,
    [ServiceName] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [Quantity] INT NOT NULL DEFAULT 1,
    [UnitPrice] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [TotalPrice] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Currency] NVARCHAR(3) NOT NULL DEFAULT 'USD',
    [Status] INT NOT NULL DEFAULT 1,
    [RequestedDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [ScheduledDateTime] DATETIME2 NULL,
    [DeliveryDateTime] DATETIME2 NULL,
    [CompletedDateTime] DATETIME2 NULL,
    [CancelledDateTime] DATETIME2 NULL,
    [Vendor] NVARCHAR(200) NULL,
    [VendorContact] NVARCHAR(500) NULL,
    [VendorReference] NVARCHAR(100) NULL,
    [InternalStaffAssigned] UNIQUEIDENTIFIER NULL,
    [ExternalStaffRequired] BIT NOT NULL DEFAULT 0,
    [ExternalStaffCount] INT NULL,
    [ExternalStaffCost] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [SetupRequired] BIT NOT NULL DEFAULT 0,
    [SetupTime] INT NULL,
    [ServiceDuration] INT NULL,
    [CleanupTime] INT NULL,
    [SpecialInstructions] NVARCHAR(2000) NULL,
    [TechnicalRequirements] NVARCHAR(1000) NULL,
    [EquipmentRequired] NVARCHAR(MAX) NULL,
    [PowerRequired] BIT NOT NULL DEFAULT 0,
    [WaterRequired] BIT NOT NULL DEFAULT 0,
    [InternetRequired] BIT NOT NULL DEFAULT 0,
    [StorageRequired] BIT NOT NULL DEFAULT 0,
    [RefrigerationRequired] BIT NOT NULL DEFAULT 0,
    [SpecialAccessRequired] BIT NOT NULL DEFAULT 0,
    [ContractRequired] BIT NOT NULL DEFAULT 0,
    [ContractSigned] BIT NOT NULL DEFAULT 0,
    [ContractSignedDate] DATE NULL,
    [InsuranceRequired] BIT NOT NULL DEFAULT 0,
    [InsuranceProvided] BIT NOT NULL DEFAULT 0,
    [InsuranceDetails] NVARCHAR(500) NULL,
    [LicenseRequired] BIT NOT NULL DEFAULT 0,
    [LicenseNumber] NVARCHAR(100) NULL,
    [QualityRating] INT NULL,
    [QualityFeedback] NVARCHAR(1000) NULL,
    [CustomerSatisfaction] INT NULL,
    [InternalRating] INT NULL,
    [Notes] NVARCHAR(2000) NULL,
    [InternalNotes] NVARCHAR(2000) NULL,
    [CancellationReason] NVARCHAR(500) NULL,
    [CancelledBy] UNIQUEIDENTIFIER NULL,
    [RefundAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [RefundProcessed] BIT NOT NULL DEFAULT 0,
    [RefundDate] DATE NULL,
    [Priority] INT NOT NULL DEFAULT 2,
    [IsUrgent] BIT NOT NULL DEFAULT 0,
    [RequiresApproval] BIT NOT NULL DEFAULT 0,
    [ApprovedBy] UNIQUEIDENTIFIER NULL,
    [ApprovedDate] DATETIME2 NULL,
    [ApprovalNotes] NVARCHAR(500) NULL,
    [RecurringService] BIT NOT NULL DEFAULT 0,
    [RecurrencePattern] NVARCHAR(200) NULL,
    [NextOccurrence] DATETIME2 NULL,
    [PackageId] UNIQUEIDENTIFIER NULL,
    [PackageName] NVARCHAR(200) NULL,
    [DiscountPercentage] DECIMAL(5,2) NOT NULL DEFAULT 0,
    [DiscountAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [TaxAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [ServiceAgreementUrl] NVARCHAR(500) NULL,
    [Photos] NVARCHAR(MAX) NULL,
    [Documents] NVARCHAR(MAX) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_EventService_Event] FOREIGN KEY ([EventId]) REFERENCES [Events].[Event]([Id]),
    CONSTRAINT [FK_EventService_InternalStaff] FOREIGN KEY ([InternalStaffAssigned]) REFERENCES [Core].[Staff]([Id]),
    CONSTRAINT [CK_EventService_ServiceType] CHECK ([ServiceType] IN ('Catering', 'AudioVisual', 'Decoration', 'Photography', 'Videography', 'Entertainment', 'Security', 'Transportation', 'Cleaning', 'Setup', 'Technical', 'Coordination', 'Floral', 'Lighting', 'Other')),
    CONSTRAINT [CK_EventService_Status] CHECK ([Status] IN (1, 2, 3, 4, 5, 6, 7)), -- Requested, Quoted, Confirmed, InProgress, Completed, Cancelled, OnHold
    CONSTRAINT [CK_EventService_Quantity] CHECK ([Quantity] > 0),
    CONSTRAINT [CK_EventService_UnitPrice] CHECK ([UnitPrice] >= 0),
    CONSTRAINT [CK_EventService_TotalPrice] CHECK ([TotalPrice] >= 0),
    CONSTRAINT [CK_EventService_ExternalStaffCount] CHECK ([ExternalStaffCount] IS NULL OR [ExternalStaffCount] >= 0),
    CONSTRAINT [CK_EventService_ExternalStaffCost] CHECK ([ExternalStaffCost] >= 0),
    CONSTRAINT [CK_EventService_SetupTime] CHECK ([SetupTime] IS NULL OR [SetupTime] >= 0),
    CONSTRAINT [CK_EventService_ServiceDuration] CHECK ([ServiceDuration] IS NULL OR [ServiceDuration] > 0),
    CONSTRAINT [CK_EventService_CleanupTime] CHECK ([CleanupTime] IS NULL OR [CleanupTime] >= 0),
    CONSTRAINT [CK_EventService_QualityRating] CHECK ([QualityRating] IS NULL OR ([QualityRating] >= 1 AND [QualityRating] <= 5)),
    CONSTRAINT [CK_EventService_CustomerSatisfaction] CHECK ([CustomerSatisfaction] IS NULL OR ([CustomerSatisfaction] >= 1 AND [CustomerSatisfaction] <= 5)),
    CONSTRAINT [CK_EventService_InternalRating] CHECK ([InternalRating] IS NULL OR ([InternalRating] >= 1 AND [InternalRating] <= 5)),
    CONSTRAINT [CK_EventService_RefundAmount] CHECK ([RefundAmount] >= 0),
    CONSTRAINT [CK_EventService_Priority] CHECK ([Priority] >= 1 AND [Priority] <= 5),
    CONSTRAINT [CK_EventService_DiscountPercentage] CHECK ([DiscountPercentage] >= 0 AND [DiscountPercentage] <= 100),
    CONSTRAINT [CK_EventService_DiscountAmount] CHECK ([DiscountAmount] >= 0),
    CONSTRAINT [CK_EventService_TaxAmount] CHECK ([TaxAmount] >= 0),
    CONSTRAINT [CK_EventService_ExternalStaffRequired] CHECK ([ExternalStaffRequired] IN (0, 1)),
    CONSTRAINT [CK_EventService_SetupRequired] CHECK ([SetupRequired] IN (0, 1)),
    CONSTRAINT [CK_EventService_PowerRequired] CHECK ([PowerRequired] IN (0, 1)),
    CONSTRAINT [CK_EventService_WaterRequired] CHECK ([WaterRequired] IN (0, 1)),
    CONSTRAINT [CK_EventService_InternetRequired] CHECK ([InternetRequired] IN (0, 1)),
    CONSTRAINT [CK_EventService_StorageRequired] CHECK ([StorageRequired] IN (0, 1)),
    CONSTRAINT [CK_EventService_RefrigerationRequired] CHECK ([RefrigerationRequired] IN (0, 1)),
    CONSTRAINT [CK_EventService_SpecialAccessRequired] CHECK ([SpecialAccessRequired] IN (0, 1)),
    CONSTRAINT [CK_EventService_ContractRequired] CHECK ([ContractRequired] IN (0, 1)),
    CONSTRAINT [CK_EventService_ContractSigned] CHECK ([ContractSigned] IN (0, 1)),
    CONSTRAINT [CK_EventService_InsuranceRequired] CHECK ([InsuranceRequired] IN (0, 1)),
    CONSTRAINT [CK_EventService_InsuranceProvided] CHECK ([InsuranceProvided] IN (0, 1)),
    CONSTRAINT [CK_EventService_LicenseRequired] CHECK ([LicenseRequired] IN (0, 1)),
    CONSTRAINT [CK_EventService_RefundProcessed] CHECK ([RefundProcessed] IN (0, 1)),
    CONSTRAINT [CK_EventService_IsUrgent] CHECK ([IsUrgent] IN (0, 1)),
    CONSTRAINT [CK_EventService_RequiresApproval] CHECK ([RequiresApproval] IN (0, 1)),
    CONSTRAINT [CK_EventService_RecurringService] CHECK ([RecurringService] IN (0, 1)),
    CONSTRAINT [CK_EventService_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for EventService table
CREATE NONCLUSTERED INDEX [IX_EventService_EventId] ON [Events].[EventService] ([EventId]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_ServiceType] ON [Events].[EventService] ([ServiceType]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_Status] ON [Events].[EventService] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_RequestedDate] ON [Events].[EventService] ([RequestedDate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_ScheduledDateTime] ON [Events].[EventService] ([ScheduledDateTime]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_Vendor] ON [Events].[EventService] ([Vendor]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_InternalStaffAssigned] ON [Events].[EventService] ([InternalStaffAssigned]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_Priority] ON [Events].[EventService] ([Priority]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_IsUrgent] ON [Events].[EventService] ([IsUrgent]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_RequiresApproval] ON [Events].[EventService] ([RequiresApproval]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_QualityRating] ON [Events].[EventService] ([QualityRating]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_CustomerSatisfaction] ON [Events].[EventService] ([CustomerSatisfaction]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_RecurringService] ON [Events].[EventService] ([RecurringService]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_NextOccurrence] ON [Events].[EventService] ([NextOccurrence]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_PackageId] ON [Events].[EventService] ([PackageId]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_ContractSigned] ON [Events].[EventService] ([ContractSigned]);
GO
CREATE NONCLUSTERED INDEX [IX_EventService_EventId_ServiceType] ON [Events].[EventService] ([EventId], [ServiceType]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_EventService_Status_ScheduledDateTime] ON [Events].[EventService] ([Status], [ScheduledDateTime]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_EventService_ServiceType_Status] ON [Events].[EventService] ([ServiceType], [Status]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_EventService_InternalStaffAssigned_Status] ON [Events].[EventService] ([InternalStaffAssigned], [Status]) WHERE [IsDeleted] = 0;
GO
