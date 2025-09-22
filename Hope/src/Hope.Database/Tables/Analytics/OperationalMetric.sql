-- OperationalMetric table - Operational performance metrics and KPIs
CREATE TABLE [Analytics].[OperationalMetric] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [MetricDate] DATE NOT NULL,
    [MetricCategory] NVARCHAR(50) NOT NULL,
    [MetricName] NVARCHAR(100) NOT NULL,
    [MetricValue] DECIMAL(18,4) NOT NULL,
    [MetricUnit] NVARCHAR(20) NULL,
    [TargetValue] DECIMAL(18,4) NULL,
    [BenchmarkValue] DECIMAL(18,4) NULL,
    [PerformanceScore] DECIMAL(5,2) NULL,
    [TrendDirection] NVARCHAR(20) NULL,
    [VarianceFromTarget] DECIMAL(18,4) NULL,
    [VariancePercentage] DECIMAL(8,4) NULL,
    [BusinessImpact] NVARCHAR(50) NULL,
    [ActionRequired] BIT NOT NULL DEFAULT 0,
    [AlertThreshold] DECIMAL(18,4) NULL,
    [CriticalThreshold] DECIMAL(18,4) NULL,
    [DataSource] NVARCHAR(100) NULL,
    [CalculationMethod] NVARCHAR(200) NULL,
    [Frequency] NVARCHAR(20) NULL,
    [ResponsibleDepartment] NVARCHAR(100) NULL,
    [LastImprovement] DATE NULL,
    [ImprovementTarget] DECIMAL(18,4) NULL,
    [ImprovementDeadline] DATE NULL,
    [ROIImpact] DECIMAL(18,2) NULL,
    [CostImpact] DECIMAL(18,2) NULL,
    [EfficiencyGain] DECIMAL(5,2) NULL,
    [QualityImpact] DECIMAL(5,2) NULL,
    [CustomerImpact] DECIMAL(5,2) NULL,
    [EmployeeImpact] DECIMAL(5,2) NULL,
    [EnvironmentalImpact] DECIMAL(5,2) NULL,
    [ComplianceImpact] DECIMAL(5,2) NULL,
    [RiskLevel] NVARCHAR(20) NULL,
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
    
    CONSTRAINT [FK_OperationalMetric_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [CK_OperationalMetric_MetricCategory] CHECK ([MetricCategory] IN ('Efficiency', 'Quality', 'Financial', 'Customer', 'Employee', 'Environmental', 'Safety', 'Compliance')),
    CONSTRAINT [CK_OperationalMetric_TrendDirection] CHECK ([TrendDirection] IS NULL OR [TrendDirection] IN ('Up', 'Down', 'Stable', 'Volatile')),
    CONSTRAINT [CK_OperationalMetric_BusinessImpact] CHECK ([BusinessImpact] IS NULL OR [BusinessImpact] IN ('High', 'Medium', 'Low', 'Critical')),
    CONSTRAINT [CK_OperationalMetric_RiskLevel] CHECK ([RiskLevel] IS NULL OR [RiskLevel] IN ('Low', 'Medium', 'High', 'Critical')),
    CONSTRAINT [CK_OperationalMetric_Frequency] CHECK ([Frequency] IS NULL OR [Frequency] IN ('Daily', 'Weekly', 'Monthly', 'Quarterly', 'Yearly')),
    CONSTRAINT [CK_OperationalMetric_ActionRequired] CHECK ([ActionRequired] IN (0, 1)),
    CONSTRAINT [CK_OperationalMetric_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_OperationalMetric_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for OperationalMetric table
GO
CREATE NONCLUSTERED INDEX [IX_OperationalMetric_HotelId] ON [Analytics].[OperationalMetric] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_OperationalMetric_MetricDate] ON [Analytics].[OperationalMetric] ([MetricDate]);
GO
CREATE NONCLUSTERED INDEX [IX_OperationalMetric_MetricCategory] ON [Analytics].[OperationalMetric] ([MetricCategory]);
GO
CREATE NONCLUSTERED INDEX [IX_OperationalMetric_PerformanceScore] ON [Analytics].[OperationalMetric] ([PerformanceScore]);
GO
CREATE NONCLUSTERED INDEX [IX_OperationalMetric_TrendDirection] ON [Analytics].[OperationalMetric] ([TrendDirection]);
GO
CREATE NONCLUSTERED INDEX [IX_OperationalMetric_ActionRequired] ON [Analytics].[OperationalMetric] ([ActionRequired]);
GO
CREATE NONCLUSTERED INDEX [IX_OperationalMetric_IsActive] ON [Analytics].[OperationalMetric] ([IsActive]);
GO

