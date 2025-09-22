-- EventSpaceUnavailability table - Event space unavailability periods
CREATE TABLE [Events].[EventSpaceUnavailability] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [EventSpaceId] UNIQUEIDENTIFIER NOT NULL,
    [UnavailabilityType] NVARCHAR(50) NOT NULL,
    [Reason] NVARCHAR(200) NOT NULL,
    [StartDateTime] DATETIME2 NOT NULL,
    [EndDateTime] DATETIME2 NOT NULL,
    [IsRecurring] BIT NOT NULL DEFAULT 0,
    [RecurrencePattern] NVARCHAR(200) NULL,
    [RecurrenceEndDate] DATE NULL,
    [IsAllDay] BIT NOT NULL DEFAULT 0,
    [Priority] INT NOT NULL DEFAULT 2,
    [Status] INT NOT NULL DEFAULT 1,
    [Notes] NVARCHAR(1000) NULL,
    [InternalNotes] NVARCHAR(1000) NULL,
    [CreatedReason] NVARCHAR(500) NULL,
    [MaintenanceType] NVARCHAR(100) NULL,
    [MaintenanceContractor] NVARCHAR(200) NULL,
    [MaintenanceContact] NVARCHAR(500) NULL,
    [EstimatedCost] DECIMAL(18,2) NULL,
    [ActualCost] DECIMAL(18,2) NULL,
    [WorkOrderNumber] NVARCHAR(50) NULL,
    [CompletionStatus] INT NOT NULL DEFAULT 1,
    [CompletionDate] DATETIME2 NULL,
    [CompletionNotes] NVARCHAR(1000) NULL,
    [QualityRating] INT NULL,
    [NextMaintenanceDate] DATE NULL,
    [AffectedEvents] NVARCHAR(MAX) NULL,
    [AlternativeSpaces] NVARCHAR(MAX) NULL,
    [NotificationsSent] BIT NOT NULL DEFAULT 0,
    [NotificationDate] DATETIME2 NULL,
    [ApprovalRequired] BIT NOT NULL DEFAULT 0,
    [ApprovedBy] UNIQUEIDENTIFIER NULL,
    [ApprovalDate] DATETIME2 NULL,
    [ApprovalNotes] NVARCHAR(500) NULL,
    [CancelledDate] DATETIME2 NULL,
    [CancellationReason] NVARCHAR(500) NULL,
    [CancelledBy] UNIQUEIDENTIFIER NULL,
    [BookingConflicts] INT NOT NULL DEFAULT 0,
    [ConflictResolution] NVARCHAR(1000) NULL,
    [EmergencyUnavailability] BIT NOT NULL DEFAULT 0,
    [SafetyIssue] BIT NOT NULL DEFAULT 0,
    [SafetyDetails] NVARCHAR(1000) NULL,
    [HealthDepartmentInvolved] BIT NOT NULL DEFAULT 0,
    [InsuranceClaim] BIT NOT NULL DEFAULT 0,
    [InsuranceClaimNumber] NVARCHAR(100) NULL,
    [LegalIssue] BIT NOT NULL DEFAULT 0,
    [LegalDetails] NVARCHAR(1000) NULL,
    [MediaAttention] BIT NOT NULL DEFAULT 0,
    [PublicNoticeRequired] BIT NOT NULL DEFAULT 0,
    [PublicNoticeText] NVARCHAR(2000) NULL,
    [WebsiteUpdateRequired] BIT NOT NULL DEFAULT 0,
    [WebsiteUpdated] BIT NOT NULL DEFAULT 0,
    [DocumentationRequired] BIT NOT NULL DEFAULT 0,
    [DocumentationCompleted] BIT NOT NULL DEFAULT 0,
    [DocumentLinks] NVARCHAR(MAX) NULL,
    [PhotosBefore] NVARCHAR(MAX) NULL,
    [PhotosAfter] NVARCHAR(MAX) NULL,
    [VideoDocumentation] NVARCHAR(MAX) NULL,
    [EnvironmentalImpact] NVARCHAR(500) NULL,
    [WasteDisposal] NVARCHAR(500) NULL,
    [PermitsRequired] BIT NOT NULL DEFAULT 0,
    [PermitNumbers] NVARCHAR(500) NULL,
    [InspectionRequired] BIT NOT NULL DEFAULT 0,
    [InspectionDate] DATE NULL,
    [InspectionResults] NVARCHAR(1000) NULL,
    [CertificationRequired] BIT NOT NULL DEFAULT 0,
    [CertificationDate] DATE NULL,
    [CertificationNumber] NVARCHAR(100) NULL,
    [FollowUpRequired] BIT NOT NULL DEFAULT 0,
    [FollowUpDate] DATE NULL,
    [FollowUpCompleted] BIT NOT NULL DEFAULT 0,
    [LessonsLearned] NVARCHAR(2000) NULL,
    [PreventiveMeasures] NVARCHAR(2000) NULL,
    [BudgetImpact] DECIMAL(18,2) NULL,
    [RevenueImpact] DECIMAL(18,2) NULL,
    [CustomerCompensation] DECIMAL(18,2) NULL,
    [StaffImpact] NVARCHAR(1000) NULL,
    [TrainingRequired] BIT NOT NULL DEFAULT 0,
    [TrainingCompleted] BIT NOT NULL DEFAULT 0,
    [PolicyChanges] NVARCHAR(1000) NULL,
    [ProcedureChanges] NVARCHAR(1000) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_EventSpaceUnavailability_EventSpace] FOREIGN KEY ([EventSpaceId]) REFERENCES [Events].[EventSpace]([Id]),
    CONSTRAINT [FK_EventSpaceUnavailability_ApprovedBy] FOREIGN KEY ([ApprovedBy]) REFERENCES [Core].[Staff]([Id]),
    CONSTRAINT [CK_EventSpaceUnavailability_UnavailabilityType] CHECK ([UnavailabilityType] IN ('Maintenance', 'Renovation', 'Cleaning', 'Setup', 'Private', 'Seasonal', 'Holiday', 'Emergency', 'Inspection', 'Repair', 'Other')),
    CONSTRAINT [CK_EventSpaceUnavailability_Status] CHECK ([Status] IN (1, 2, 3, 4, 5)), -- Scheduled, InProgress, Completed, Cancelled, Postponed
    CONSTRAINT [CK_EventSpaceUnavailability_CompletionStatus] CHECK ([CompletionStatus] IN (1, 2, 3, 4, 5)), -- NotStarted, InProgress, Completed, PartiallyCompleted, Failed
    CONSTRAINT [CK_EventSpaceUnavailability_EndDateTime] CHECK ([EndDateTime] > [StartDateTime]),
    CONSTRAINT [CK_EventSpaceUnavailability_Priority] CHECK ([Priority] >= 1 AND [Priority] <= 5),
    CONSTRAINT [CK_EventSpaceUnavailability_EstimatedCost] CHECK ([EstimatedCost] IS NULL OR [EstimatedCost] >= 0),
    CONSTRAINT [CK_EventSpaceUnavailability_ActualCost] CHECK ([ActualCost] IS NULL OR [ActualCost] >= 0),
    CONSTRAINT [CK_EventSpaceUnavailability_QualityRating] CHECK ([QualityRating] IS NULL OR ([QualityRating] >= 1 AND [QualityRating] <= 5)),
    CONSTRAINT [CK_EventSpaceUnavailability_BookingConflicts] CHECK ([BookingConflicts] >= 0),
    CONSTRAINT [CK_EventSpaceUnavailability_BudgetImpact] CHECK ([BudgetImpact] IS NULL OR [BudgetImpact] >= 0),
    CONSTRAINT [CK_EventSpaceUnavailability_RevenueImpact] CHECK ([RevenueImpact] IS NULL OR [RevenueImpact] >= 0),
    CONSTRAINT [CK_EventSpaceUnavailability_CustomerCompensation] CHECK ([CustomerCompensation] IS NULL OR [CustomerCompensation] >= 0),
    CONSTRAINT [CK_EventSpaceUnavailability_IsRecurring] CHECK ([IsRecurring] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_IsAllDay] CHECK ([IsAllDay] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_NotificationsSent] CHECK ([NotificationsSent] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_ApprovalRequired] CHECK ([ApprovalRequired] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_EmergencyUnavailability] CHECK ([EmergencyUnavailability] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_SafetyIssue] CHECK ([SafetyIssue] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_HealthDepartmentInvolved] CHECK ([HealthDepartmentInvolved] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_InsuranceClaim] CHECK ([InsuranceClaim] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_LegalIssue] CHECK ([LegalIssue] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_MediaAttention] CHECK ([MediaAttention] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_PublicNoticeRequired] CHECK ([PublicNoticeRequired] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_WebsiteUpdateRequired] CHECK ([WebsiteUpdateRequired] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_WebsiteUpdated] CHECK ([WebsiteUpdated] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_DocumentationRequired] CHECK ([DocumentationRequired] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_DocumentationCompleted] CHECK ([DocumentationCompleted] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_PermitsRequired] CHECK ([PermitsRequired] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_InspectionRequired] CHECK ([InspectionRequired] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_CertificationRequired] CHECK ([CertificationRequired] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_FollowUpRequired] CHECK ([FollowUpRequired] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_FollowUpCompleted] CHECK ([FollowUpCompleted] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_TrainingRequired] CHECK ([TrainingRequired] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_TrainingCompleted] CHECK ([TrainingCompleted] IN (0, 1)),
    CONSTRAINT [CK_EventSpaceUnavailability_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for EventSpaceUnavailability table
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_EventSpaceId] ON [Events].[EventSpaceUnavailability] ([EventSpaceId]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_UnavailabilityType] ON [Events].[EventSpaceUnavailability] ([UnavailabilityType]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_Status] ON [Events].[EventSpaceUnavailability] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_StartDateTime] ON [Events].[EventSpaceUnavailability] ([StartDateTime]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_EndDateTime] ON [Events].[EventSpaceUnavailability] ([EndDateTime]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_Priority] ON [Events].[EventSpaceUnavailability] ([Priority]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_IsRecurring] ON [Events].[EventSpaceUnavailability] ([IsRecurring]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_CompletionStatus] ON [Events].[EventSpaceUnavailability] ([CompletionStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_CompletionDate] ON [Events].[EventSpaceUnavailability] ([CompletionDate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_ApprovedBy] ON [Events].[EventSpaceUnavailability] ([ApprovedBy]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_EmergencyUnavailability] ON [Events].[EventSpaceUnavailability] ([EmergencyUnavailability]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_SafetyIssue] ON [Events].[EventSpaceUnavailability] ([SafetyIssue]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_NextMaintenanceDate] ON [Events].[EventSpaceUnavailability] ([NextMaintenanceDate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_FollowUpDate] ON [Events].[EventSpaceUnavailability] ([FollowUpDate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_InspectionDate] ON [Events].[EventSpaceUnavailability] ([InspectionDate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_WorkOrderNumber] ON [Events].[EventSpaceUnavailability] ([WorkOrderNumber]) WHERE [WorkOrderNumber] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_InsuranceClaimNumber] ON [Events].[EventSpaceUnavailability] ([InsuranceClaimNumber]) WHERE [InsuranceClaimNumber] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_EventSpaceId_StartDateTime] ON [Events].[EventSpaceUnavailability] ([EventSpaceId], [StartDateTime]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_StartDateTime_EndDateTime] ON [Events].[EventSpaceUnavailability] ([StartDateTime], [EndDateTime]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_Status_StartDateTime] ON [Events].[EventSpaceUnavailability] ([Status], [StartDateTime]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceUnavailability_UnavailabilityType_Status] ON [Events].[EventSpaceUnavailability] ([UnavailabilityType], [Status]) WHERE [IsDeleted] = 0;
GO

