-- SmartAlert table - Intelligent alerting system for anomalies and opportunities
CREATE TABLE [Analytics].[SmartAlert] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [AlertType] NVARCHAR(50) NOT NULL,
    [AlertCategory] NVARCHAR(50) NOT NULL,
    [Severity] NVARCHAR(20) NOT NULL,
    [Priority] INT NOT NULL DEFAULT 2,
    [Title] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(1000) NOT NULL,
    [TriggerCondition] NVARCHAR(500) NOT NULL,
    [TriggerValue] DECIMAL(18,4) NULL,
    [ThresholdValue] DECIMAL(18,4) NULL,
    [CurrentValue] DECIMAL(18,4) NULL,
    [VarianceFromNormal] DECIMAL(18,4) NULL,
    [ConfidenceLevel] DECIMAL(5,2) NULL,
    [DataSource] NVARCHAR(100) NULL,
    [MetricName] NVARCHAR(100) NULL,
    [DetectionTime] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [FirstOccurrence] DATETIME2 NULL,
    [LastOccurrence] DATETIME2 NULL,
    [FrequencyCount] INT NOT NULL DEFAULT 1,
    [BusinessImpact] NVARCHAR(50) NULL,
    [FinancialImpact] DECIMAL(18,2) NULL,
    [CustomerImpact] NVARCHAR(50) NULL,
    [OperationalImpact] NVARCHAR(50) NULL,
    [ReputationImpact] NVARCHAR(50) NULL,
    [UrgencyLevel] NVARCHAR(20) NULL,
    [EstimatedResolutionTime] INT NULL,
    [RecommendedActions] NVARCHAR(MAX) NULL,
    [AutomatedResponse] NVARCHAR(500) NULL,
    [EscalationPath] NVARCHAR(500) NULL,
    [Status] NVARCHAR(50) NOT NULL DEFAULT 'Active',
    [AssignedTo] UNIQUEIDENTIFIER NULL,
    [AssignedAt] DATETIME2 NULL,
    [AcknowledgedBy] UNIQUEIDENTIFIER NULL,
    [AcknowledgedAt] DATETIME2 NULL,
    [ResolvedBy] UNIQUEIDENTIFIER NULL,
    [ResolvedAt] DATETIME2 NULL,
    [ResolutionNotes] NVARCHAR(1000) NULL,
    [ResolutionTime] INT NULL,
    [PreventionMeasures] NVARCHAR(1000) NULL,
    [LessonsLearned] NVARCHAR(1000) NULL,
    [FollowUpRequired] BIT NOT NULL DEFAULT 0,
    [FollowUpDate] DATE NULL,
    [FollowUpCompleted] BIT NOT NULL DEFAULT 0,
    [RecurrencePattern] NVARCHAR(200) NULL,
    [RelatedAlerts] NVARCHAR(500) NULL,
    [ParentAlertId] UNIQUEIDENTIFIER NULL,
    [ChildAlertCount] INT NOT NULL DEFAULT 0,
    [NotificationsSent] INT NOT NULL DEFAULT 0,
    [EmailSent] BIT NOT NULL DEFAULT 0,
    [SMSSent] BIT NOT NULL DEFAULT 0,
    [PushNotificationSent] BIT NOT NULL DEFAULT 0,
    [SlackNotificationSent] BIT NOT NULL DEFAULT 0,
    [RecipientsNotified] NVARCHAR(500) NULL,
    [SuppressNotifications] BIT NOT NULL DEFAULT 0,
    [NotificationFrequency] NVARCHAR(50) NULL,
    [LastNotificationSent] DATETIME2 NULL,
    [NextNotificationDue] DATETIME2 NULL,
    [EscalationLevel] INT NOT NULL DEFAULT 0,
    [EscalationTriggered] BIT NOT NULL DEFAULT 0,
    [EscalationTime] DATETIME2 NULL,
    [ManagementNotified] BIT NOT NULL DEFAULT 0,
    [DashboardVisible] BIT NOT NULL DEFAULT 1,
    [ReportIncluded] BIT NOT NULL DEFAULT 1,
    [MLModelUsed] NVARCHAR(100) NULL,
    [MLConfidence] DECIMAL(5,2) NULL,
    [FalsePositiveFlag] BIT NOT NULL DEFAULT 0,
    [FeedbackProvided] BIT NOT NULL DEFAULT 0,
    [FeedbackRating] INT NULL,
    [ImprovementSuggestion] NVARCHAR(500) NULL,
    [TrainingDataUpdated] BIT NOT NULL DEFAULT 0,
    [ModelAccuracy] DECIMAL(5,2) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [ExpiryDate] DATETIME2 NULL,
    [AutoClose] BIT NOT NULL DEFAULT 0,
    [Notes] NVARCHAR(1000) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_SmartAlert_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [FK_SmartAlert_ParentAlert] FOREIGN KEY ([ParentAlertId]) REFERENCES [Analytics].[SmartAlert]([Id]),
    CONSTRAINT [CK_SmartAlert_AlertType] CHECK ([AlertType] IN ('Anomaly', 'Opportunity', 'Threshold', 'Trend', 'Performance', 'Risk', 'Compliance', 'Security')),
    CONSTRAINT [CK_SmartAlert_AlertCategory] CHECK ([AlertCategory] IN ('Revenue', 'Occupancy', 'Service', 'Maintenance', 'Staff', 'Guest', 'Inventory', 'Finance', 'Operations')),
    CONSTRAINT [CK_SmartAlert_Severity] CHECK ([Severity] IN ('Low', 'Medium', 'High', 'Critical', 'Emergency')),
    CONSTRAINT [CK_SmartAlert_Status] CHECK ([Status] IN ('Active', 'Acknowledged', 'InProgress', 'Resolved', 'Closed', 'Escalated', 'Suppressed')),
    CONSTRAINT [CK_SmartAlert_UrgencyLevel] CHECK ([UrgencyLevel] IS NULL OR [UrgencyLevel] IN ('Low', 'Medium', 'High', 'Critical', 'Emergency')),
    CONSTRAINT [CK_SmartAlert_BusinessImpact] CHECK ([BusinessImpact] IS NULL OR [BusinessImpact] IN ('Low', 'Medium', 'High', 'Critical')),
    CONSTRAINT [CK_SmartAlert_CustomerImpact] CHECK ([CustomerImpact] IS NULL OR [CustomerImpact] IN ('Low', 'Medium', 'High', 'Critical')),
    CONSTRAINT [CK_SmartAlert_OperationalImpact] CHECK ([OperationalImpact] IS NULL OR [OperationalImpact] IN ('Low', 'Medium', 'High', 'Critical')),
    CONSTRAINT [CK_SmartAlert_ReputationImpact] CHECK ([ReputationImpact] IS NULL OR [ReputationImpact] IN ('Low', 'Medium', 'High', 'Critical')),
    CONSTRAINT [CK_SmartAlert_Priority] CHECK ([Priority] >= 1 AND [Priority] <= 5),
    CONSTRAINT [CK_SmartAlert_FrequencyCount] CHECK ([FrequencyCount] >= 1),
    CONSTRAINT [CK_SmartAlert_EstimatedResolutionTime] CHECK ([EstimatedResolutionTime] IS NULL OR [EstimatedResolutionTime] > 0),
    CONSTRAINT [CK_SmartAlert_ResolutionTime] CHECK ([ResolutionTime] IS NULL OR [ResolutionTime] > 0),
    CONSTRAINT [CK_SmartAlert_ChildAlertCount] CHECK ([ChildAlertCount] >= 0),
    CONSTRAINT [CK_SmartAlert_NotificationsSent] CHECK ([NotificationsSent] >= 0),
    CONSTRAINT [CK_SmartAlert_EscalationLevel] CHECK ([EscalationLevel] >= 0),
    CONSTRAINT [CK_SmartAlert_FeedbackRating] CHECK ([FeedbackRating] IS NULL OR ([FeedbackRating] >= 1 AND [FeedbackRating] <= 5)),
    CONSTRAINT [CK_SmartAlert_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_SmartAlert_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for SmartAlert table
GO
CREATE NONCLUSTERED INDEX [IX_SmartAlert_HotelId] ON [Analytics].[SmartAlert] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_SmartAlert_AlertType] ON [Analytics].[SmartAlert] ([AlertType]);
GO
CREATE NONCLUSTERED INDEX [IX_SmartAlert_AlertCategory] ON [Analytics].[SmartAlert] ([AlertCategory]);
GO
CREATE NONCLUSTERED INDEX [IX_SmartAlert_Severity] ON [Analytics].[SmartAlert] ([Severity]);
GO
CREATE NONCLUSTERED INDEX [IX_SmartAlert_Priority] ON [Analytics].[SmartAlert] ([Priority]);
GO
CREATE NONCLUSTERED INDEX [IX_SmartAlert_Status] ON [Analytics].[SmartAlert] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_SmartAlert_DetectionTime] ON [Analytics].[SmartAlert] ([DetectionTime]);
GO
CREATE NONCLUSTERED INDEX [IX_SmartAlert_AssignedTo] ON [Analytics].[SmartAlert] ([AssignedTo]);
GO
CREATE NONCLUSTERED INDEX [IX_SmartAlert_IsActive] ON [Analytics].[SmartAlert] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_SmartAlert_ParentAlertId] ON [Analytics].[SmartAlert] ([ParentAlertId]);
GO
CREATE NONCLUSTERED INDEX [IX_SmartAlert_HotelId_Status_Priority] ON [Analytics].[SmartAlert] ([HotelId], [Status], [Priority]) WHERE [IsDeleted] = 0;
GO

