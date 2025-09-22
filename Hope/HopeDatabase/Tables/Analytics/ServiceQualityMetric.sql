-- ServiceQualityMetric table - Service quality measurements and KPIs
CREATE TABLE [Analytics].[ServiceQualityMetric] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [ServiceId] UNIQUEIDENTIFIER NULL,
    [DepartmentId] UNIQUEIDENTIFIER NULL,
    [MetricDate] DATE NOT NULL,
    [MetricType] NVARCHAR(50) NOT NULL,
    [MetricName] NVARCHAR(100) NOT NULL,
    [MetricValue] DECIMAL(18,4) NOT NULL,
    [MetricUnit] NVARCHAR(20) NULL,
    [TargetValue] DECIMAL(18,4) NULL,
    [ThresholdValue] DECIMAL(18,4) NULL,
    [PerformanceScore] DECIMAL(5,2) NULL,
    [QualityRating] INT NULL,
    [CustomerSatisfactionImpact] DECIMAL(5,2) NULL,
    [BusinessImpact] NVARCHAR(50) NULL,
    [TrendDirection] NVARCHAR(20) NULL,
    [ComparisonPeriod] NVARCHAR(50) NULL,
    [BenchmarkValue] DECIMAL(18,4) NULL,
    [IndustryAverage] DECIMAL(18,4) NULL,
    [CompetitorAverage] DECIMAL(18,4) NULL,
    [ImprovementOpportunity] DECIMAL(18,2) NULL,
    [RootCauseAnalysis] NVARCHAR(1000) NULL,
    [CorrectiveActions] NVARCHAR(1000) NULL,
    [PreventiveActions] NVARCHAR(1000) NULL,
    [ResponsibleTeam] NVARCHAR(200) NULL,
    [ActionDueDate] DATE NULL,
    [ActionCompletionDate] DATE NULL,
    [ActionEffectiveness] DECIMAL(5,2) NULL,
    [FollowUpRequired] BIT NOT NULL DEFAULT 0,
    [EscalationRequired] BIT NOT NULL DEFAULT 0,
    [EscalationLevel] INT NULL,
    [AlertGenerated] BIT NOT NULL DEFAULT 0,
    [NotificationSent] BIT NOT NULL DEFAULT 0,
    [StakeholdersNotified] NVARCHAR(500) NULL,
    [DocumentationRequired] BIT NOT NULL DEFAULT 0,
    [DocumentationCompleted] BIT NOT NULL DEFAULT 0,
    [TrainingRequired] BIT NOT NULL DEFAULT 0,
    [TrainingProvided] BIT NOT NULL DEFAULT 0,
    [ProcessImprovementRequired] BIT NOT NULL DEFAULT 0,
    [ProcessImprovementImplemented] BIT NOT NULL DEFAULT 0,
    [CostImpact] DECIMAL(18,2) NULL,
    [RevenueImpact] DECIMAL(18,2) NULL,
    [CustomerRetentionImpact] DECIMAL(5,2) NULL,
    [EmployeeSatisfactionImpact] DECIMAL(5,2) NULL,
    [OperationalEfficiencyImpact] DECIMAL(5,2) NULL,
    [DataSource] NVARCHAR(100) NULL,
    [DataQuality] DECIMAL(3,1) NULL,
    [CollectionMethod] NVARCHAR(100) NULL,
    [ValidationStatus] NVARCHAR(50) NULL,
    [AnalysisMethod] NVARCHAR(100) NULL,
    [StatisticalSignificance] DECIMAL(5,2) NULL,
    [ConfidenceInterval] NVARCHAR(50) NULL,
    [SampleSize] INT NULL,
    [ResponseRate] DECIMAL(5,2) NULL,
    [BiasAssessment] NVARCHAR(500) NULL,
    [LimitationsNoted] NVARCHAR(500) NULL,
    [RecommendedFrequency] NVARCHAR(50) NULL,
    [NextMeasurementDate] DATE NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [Notes] NVARCHAR(1000) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_ServiceQualityMetric_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [FK_ServiceQualityMetric_Service] FOREIGN KEY ([ServiceId]) REFERENCES [Core].[Service]([Id]),
    CONSTRAINT [FK_ServiceQualityMetric_Department] FOREIGN KEY ([DepartmentId]) REFERENCES [Core].[Department]([Id]),
    CONSTRAINT [CK_ServiceQualityMetric_MetricType] CHECK ([MetricType] IN ('Performance', 'Quality', 'Efficiency', 'Satisfaction', 'Compliance', 'Safety')),
    CONSTRAINT [CK_ServiceQualityMetric_BusinessImpact] CHECK ([BusinessImpact] IS NULL OR [BusinessImpact] IN ('High', 'Medium', 'Low', 'Critical')),
    CONSTRAINT [CK_ServiceQualityMetric_TrendDirection] CHECK ([TrendDirection] IS NULL OR [TrendDirection] IN ('Up', 'Down', 'Stable', 'Volatile')),
    CONSTRAINT [CK_ServiceQualityMetric_ValidationStatus] CHECK ([ValidationStatus] IS NULL OR [ValidationStatus] IN ('Pending', 'Validated', 'Rejected', 'NeedsReview')),
    CONSTRAINT [CK_ServiceQualityMetric_QualityRating] CHECK ([QualityRating] IS NULL OR ([QualityRating] >= 1 AND [QualityRating] <= 10)),
    CONSTRAINT [CK_ServiceQualityMetric_EscalationLevel] CHECK ([EscalationLevel] IS NULL OR ([EscalationLevel] >= 1 AND [EscalationLevel] <= 5)),
    CONSTRAINT [CK_ServiceQualityMetric_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_ServiceQualityMetric_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for ServiceQualityMetric table
GO
CREATE NONCLUSTERED INDEX [IX_ServiceQualityMetric_HotelId] ON [Analytics].[ServiceQualityMetric] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceQualityMetric_ServiceId] ON [Analytics].[ServiceQualityMetric] ([ServiceId]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceQualityMetric_DepartmentId] ON [Analytics].[ServiceQualityMetric] ([DepartmentId]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceQualityMetric_MetricDate] ON [Analytics].[ServiceQualityMetric] ([MetricDate]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceQualityMetric_MetricType] ON [Analytics].[ServiceQualityMetric] ([MetricType]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceQualityMetric_PerformanceScore] ON [Analytics].[ServiceQualityMetric] ([PerformanceScore]);
GO
CREATE NONCLUSTERED INDEX [IX_ServiceQualityMetric_IsActive] ON [Analytics].[ServiceQualityMetric] ([IsActive]);
GO

