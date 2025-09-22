-- ServiceOrder table - Guest service requests and orders
CREATE TABLE [Core].[ServiceOrder] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [ReservationId] UNIQUEIDENTIFIER NOT NULL,
    [ServiceId] UNIQUEIDENTIFIER NOT NULL,
    [OrderNumber] NVARCHAR(20) NOT NULL,
    [Quantity] INT NOT NULL DEFAULT 1,
    [UnitPrice] DECIMAL(18,2) NOT NULL,
    [TotalPrice] DECIMAL(18,2) NOT NULL,
    [Currency] NVARCHAR(3) NOT NULL DEFAULT 'USD',
    [Status] INT NOT NULL DEFAULT 1,
    [RequestedDateTime] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [ScheduledDateTime] DATETIME2 NULL,
    [StartedAt] DATETIME2 NULL,
    [CompletedAt] DATETIME2 NULL,
    [CancelledAt] DATETIME2 NULL,
    [SpecialInstructions] NVARCHAR(1000) NULL,
    [Location] NVARCHAR(200) NULL,
    [AssignedTo] UNIQUEIDENTIFIER NULL,
    [EstimatedDuration] INT NULL,
    [ActualDuration] INT NULL,
    [CancellationReason] NVARCHAR(500) NULL,
    [CancelledBy] UNIQUEIDENTIFIER NULL,
    [CustomerRating] INT NULL,
    [CustomerFeedback] NVARCHAR(1000) NULL,
    [InternalNotes] NVARCHAR(1000) NULL,
    [Priority] INT NOT NULL DEFAULT 2,
    [IsUrgent] BIT NOT NULL DEFAULT 0,
    [RequiresApproval] BIT NOT NULL DEFAULT 0,
    [ApprovedBy] UNIQUEIDENTIFIER NULL,
    [ApprovedAt] DATETIME2 NULL,
    [ApprovalNotes] NVARCHAR(500) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_ServiceOrder_Reservation] FOREIGN KEY ([ReservationId]) REFERENCES [Core].[Reservation]([Id]),
    CONSTRAINT [FK_ServiceOrder_Service] FOREIGN KEY ([ServiceId]) REFERENCES [Core].[Service]([Id]),
    CONSTRAINT [CK_ServiceOrder_Status] CHECK ([Status] IN (1, 2, 3, 4, 5, 6, 7)), -- Requested, Scheduled, InProgress, Completed, Cancelled, OnHold, RequiresApproval
    CONSTRAINT [CK_ServiceOrder_Quantity] CHECK ([Quantity] > 0),
    CONSTRAINT [CK_ServiceOrder_UnitPrice] CHECK ([UnitPrice] >= 0),
    CONSTRAINT [CK_ServiceOrder_TotalPrice] CHECK ([TotalPrice] >= 0),
    CONSTRAINT [CK_ServiceOrder_EstimatedDuration] CHECK ([EstimatedDuration] IS NULL OR [EstimatedDuration] > 0),
    CONSTRAINT [CK_ServiceOrder_ActualDuration] CHECK ([ActualDuration] IS NULL OR [ActualDuration] > 0),
    CONSTRAINT [CK_ServiceOrder_CustomerRating] CHECK ([CustomerRating] IS NULL OR ([CustomerRating] >= 1 AND [CustomerRating] <= 5)),
    CONSTRAINT [CK_ServiceOrder_Priority] CHECK ([Priority] >= 1 AND [Priority] <= 5),
    CONSTRAINT [CK_ServiceOrder_IsUrgent] CHECK ([IsUrgent] IN (0, 1)),
    CONSTRAINT [CK_ServiceOrder_RequiresApproval] CHECK ([RequiresApproval] IN (0, 1)),
    CONSTRAINT [CK_ServiceOrder_IsDeleted] CHECK ([IsDeleted] IN (0, 1)),
    );
GO

-- Indexes for ServiceOrder table
CREATE UNIQUE NONCLUSTERED INDEX [IX_ServiceOrder_OrderNumber] ON [Core].[ServiceOrder] ([OrderNumber]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_ServiceOrder_ReservationId] ON [Core].[ServiceOrder] ([ReservationId]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceOrder_ServiceId] ON [Core].[ServiceOrder] ([ServiceId]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceOrder_Status] ON [Core].[ServiceOrder] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceOrder_RequestedDateTime] ON [Core].[ServiceOrder] ([RequestedDateTime]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceOrder_ScheduledDateTime] ON [Core].[ServiceOrder] ([ScheduledDateTime]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceOrder_AssignedTo] ON [Core].[ServiceOrder] ([AssignedTo]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceOrder_Priority] ON [Core].[ServiceOrder] ([Priority]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceOrder_IsUrgent] ON [Core].[ServiceOrder] ([IsUrgent]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceOrder_CustomerRating] ON [Core].[ServiceOrder] ([CustomerRating]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceOrder_CompletedAt] ON [Core].[ServiceOrder] ([CompletedAt]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceOrder_Status_RequestedDateTime] ON [Core].[ServiceOrder] ([Status], [RequestedDateTime]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_ServiceOrder_AssignedTo_Status] ON [Core].[ServiceOrder] ([AssignedTo], [Status]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_ServiceOrder_ReservationId_Status] ON [Core].[ServiceOrder] ([ReservationId], [Status]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_ServiceOrder_ServiceId_RequestedDateTime] ON [Core].[ServiceOrder] ([ServiceId], [RequestedDateTime]) WHERE [IsDeleted] = 0;
GO

