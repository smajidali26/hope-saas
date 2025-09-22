-- MaintenanceRequest table - Hotel maintenance and repair requests
CREATE TABLE [Core].[MaintenanceRequest] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [RequestNumber] NVARCHAR(20) NOT NULL,
    [RoomId] UNIQUEIDENTIFIER NULL,
    [Location] NVARCHAR(200) NOT NULL,
    [RequestType] NVARCHAR(50) NOT NULL,
    [Priority] INT NOT NULL DEFAULT 2,
    [Status] INT NOT NULL DEFAULT 1,
    [Title] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(2000) NOT NULL,
    [ReportedBy] UNIQUEIDENTIFIER NOT NULL,
    [ReportedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [AssignedTo] UNIQUEIDENTIFIER NULL,
    [AssignedAt] DATETIME2 NULL,
    [StartedAt] DATETIME2 NULL,
    [CompletedAt] DATETIME2 NULL,
    [EstimatedCost] DECIMAL(18,2) NULL,
    [ActualCost] DECIMAL(18,2) NULL,
    [EstimatedDuration] INT NULL,
    [ActualDuration] INT NULL,
    [WorkPerformed] NVARCHAR(2000) NULL,
    [PartsUsed] NVARCHAR(1000) NULL,
    [Vendor] NVARCHAR(200) NULL,
    [VendorContact] NVARCHAR(500) NULL,
    [WarrantyInfo] NVARCHAR(500) NULL,
    [Images] NVARCHAR(MAX) NULL,
    [CompletionNotes] NVARCHAR(1000) NULL,
    [QualityRating] INT NULL,
    [FollowUpRequired] BIT NOT NULL DEFAULT 0,
    [FollowUpDate] DATE NULL,
    [FollowUpNotes] NVARCHAR(1000) NULL,
    [CancelledAt] DATETIME2 NULL,
    [CancellationReason] NVARCHAR(500) NULL,
    [CancelledBy] UNIQUEIDENTIFIER NULL,
    [IsEmergency] BIT NOT NULL DEFAULT 0,
    [AffectsGuestExperience] BIT NOT NULL DEFAULT 0,
    [RecurringIssue] BIT NOT NULL DEFAULT 0,
    [PreventiveMaintenance] BIT NOT NULL DEFAULT 0,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_MaintenanceRequest_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [FK_MaintenanceRequest_Room] FOREIGN KEY ([RoomId]) REFERENCES [Core].[Room]([Id]),
    CONSTRAINT [FK_MaintenanceRequest_ReportedBy] FOREIGN KEY ([ReportedBy]) REFERENCES [Core].[Staff]([Id]),
    CONSTRAINT [FK_MaintenanceRequest_AssignedTo] FOREIGN KEY ([AssignedTo]) REFERENCES [Core].[Staff]([Id]),
    CONSTRAINT [CK_MaintenanceRequest_RequestType] CHECK ([RequestType] IN ('Plumbing', 'Electrical', 'HVAC', 'Carpentry', 'Painting', 'Cleaning', 'Appliance', 'Safety', 'Security', 'General', 'Preventive', 'Emergency')),
    CONSTRAINT [CK_MaintenanceRequest_Priority] CHECK ([Priority] >= 1 AND [Priority] <= 5),
    CONSTRAINT [CK_MaintenanceRequest_Status] CHECK ([Status] IN (1, 2, 3, 4, 5, 6, 7)), -- Reported, Assigned, InProgress, Completed, OnHold, Cancelled, RequiresApproval
    CONSTRAINT [CK_MaintenanceRequest_EstimatedCost] CHECK ([EstimatedCost] IS NULL OR [EstimatedCost] >= 0),
    CONSTRAINT [CK_MaintenanceRequest_ActualCost] CHECK ([ActualCost] IS NULL OR [ActualCost] >= 0),
    CONSTRAINT [CK_MaintenanceRequest_EstimatedDuration] CHECK ([EstimatedDuration] IS NULL OR [EstimatedDuration] > 0),
    CONSTRAINT [CK_MaintenanceRequest_ActualDuration] CHECK ([ActualDuration] IS NULL OR [ActualDuration] > 0),
    CONSTRAINT [CK_MaintenanceRequest_QualityRating] CHECK ([QualityRating] IS NULL OR ([QualityRating] >= 1 AND [QualityRating] <= 5)),
    CONSTRAINT [CK_MaintenanceRequest_FollowUpRequired] CHECK ([FollowUpRequired] IN (0, 1)),
    CONSTRAINT [CK_MaintenanceRequest_IsEmergency] CHECK ([IsEmergency] IN (0, 1)),
    CONSTRAINT [CK_MaintenanceRequest_AffectsGuestExperience] CHECK ([AffectsGuestExperience] IN (0, 1)),
    CONSTRAINT [CK_MaintenanceRequest_RecurringIssue] CHECK ([RecurringIssue] IN (0, 1)),
    CONSTRAINT [CK_MaintenanceRequest_PreventiveMaintenance] CHECK ([PreventiveMaintenance] IN (0, 1)),
    CONSTRAINT [CK_MaintenanceRequest_IsDeleted] CHECK ([IsDeleted] IN (0, 1)),
    );
GO

-- Indexes for MaintenanceRequest table
CREATE UNIQUE NONCLUSTERED INDEX [IX_MaintenanceRequest_RequestNumber] ON [Core].[MaintenanceRequest] ([RequestNumber]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_HotelId] ON [Core].[MaintenanceRequest] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_RoomId] ON [Core].[MaintenanceRequest] ([RoomId]);
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_RequestType] ON [Core].[MaintenanceRequest] ([RequestType]);
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_Priority] ON [Core].[MaintenanceRequest] ([Priority]);
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_Status] ON [Core].[MaintenanceRequest] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_ReportedBy] ON [Core].[MaintenanceRequest] ([ReportedBy]);
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_AssignedTo] ON [Core].[MaintenanceRequest] ([AssignedTo]);
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_ReportedAt] ON [Core].[MaintenanceRequest] ([ReportedAt]);
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_AssignedAt] ON [Core].[MaintenanceRequest] ([AssignedAt]);
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_CompletedAt] ON [Core].[MaintenanceRequest] ([CompletedAt]);
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_IsEmergency] ON [Core].[MaintenanceRequest] ([IsEmergency]);
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_FollowUpRequired] ON [Core].[MaintenanceRequest] ([FollowUpRequired]);
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_FollowUpDate] ON [Core].[MaintenanceRequest] ([FollowUpDate]);
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_HotelId_Status_Priority] ON [Core].[MaintenanceRequest] ([HotelId], [Status], [Priority]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_AssignedTo_Status] ON [Core].[MaintenanceRequest] ([AssignedTo], [Status]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_Status_ReportedAt] ON [Core].[MaintenanceRequest] ([Status], [ReportedAt]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRequest_RoomId_Status] ON [Core].[MaintenanceRequest] ([RoomId], [Status]) WHERE [IsDeleted] = 0 AND [RoomId] IS NOT NULL;
GO

