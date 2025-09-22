-- DemandPrediction table - Hotel demand forecasting and predictions
CREATE TABLE [Analytics].[DemandPrediction] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [PredictionDate] DATE NOT NULL,
    [TargetDate] DATE NOT NULL,
    [PredictionType] NVARCHAR(50) NOT NULL,
    [TimeHorizon] NVARCHAR(20) NOT NULL,
    [DemandLevel] NVARCHAR(20) NOT NULL,
    [PredictedOccupancy] DECIMAL(5,2) NOT NULL,
    [PredictedRevenue] DECIMAL(18,2) NOT NULL,
    [PredictedADR] DECIMAL(18,2) NOT NULL,
    [ConfidenceScore] DECIMAL(5,2) NOT NULL,
    [ModelType] NVARCHAR(50) NOT NULL,
    [ModelVersion] NVARCHAR(20) NOT NULL,
    [SeasonalFactors] NVARCHAR(MAX) NULL,
    [EventImpact] NVARCHAR(MAX) NULL,
    [CompetitorActivity] NVARCHAR(500) NULL,
    [EconomicIndicators] NVARCHAR(500) NULL,
    [WeatherForecast] NVARCHAR(200) NULL,
    [MarketTrends] NVARCHAR(500) NULL,
    [BookingPace] DECIMAL(5,2) NULL,
    [LeadTimeAnalysis] NVARCHAR(500) NULL,
    [ChannelPerformance] NVARCHAR(MAX) NULL,
    [SegmentDemand] NVARCHAR(MAX) NULL,
    [PriceSensitivity] DECIMAL(5,2) NULL,
    [ElasticityFactor] DECIMAL(8,4) NULL,
    [OptimalPricing] DECIMAL(18,2) NULL,
    [RevenueOpportunity] DECIMAL(18,2) NULL,
    [RiskFactors] NVARCHAR(1000) NULL,
    [AccuracyScore] DECIMAL(5,2) NULL,
    [LastAccuracyCheck] DATETIME2 NULL,
    [AdjustmentFactors] NVARCHAR(MAX) NULL,
    [ExternalDataSources] NVARCHAR(500) NULL,
    [MachineLearningScore] DECIMAL(5,2) NULL,
    [HistoricalPatterns] NVARCHAR(MAX) NULL,
    [AnomalyDetection] NVARCHAR(500) NULL,
    [RecommendedActions] NVARCHAR(MAX) NULL,
    [ImplementationPriority] INT NULL,
    [PotentialROI] DECIMAL(18,2) NULL,
    [DataQualityIndicator] DECIMAL(3,1) NULL,
    [UpdateFrequency] NVARCHAR(20) NULL,
    [NextUpdate] DATETIME2 NULL,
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
    
    CONSTRAINT [FK_DemandPrediction_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [CK_DemandPrediction_PredictionType] CHECK ([PredictionType] IN ('Occupancy', 'Revenue', 'ADR', 'Composite', 'Segment', 'Channel')),
    CONSTRAINT [CK_DemandPrediction_TimeHorizon] CHECK ([TimeHorizon] IN ('ShortTerm', 'MediumTerm', 'LongTerm', 'Immediate')),
    CONSTRAINT [CK_DemandPrediction_DemandLevel] CHECK ([DemandLevel] IN ('Low', 'Medium', 'High', 'VeryHigh', 'Critical')),
    CONSTRAINT [CK_DemandPrediction_ModelType] CHECK ([ModelType] IN ('Statistical', 'MachineLearning', 'Hybrid', 'Manual', 'External')),
    CONSTRAINT [CK_DemandPrediction_UpdateFrequency] CHECK ([UpdateFrequency] IS NULL OR [UpdateFrequency] IN ('Hourly', 'Daily', 'Weekly', 'Monthly')),
    CONSTRAINT [CK_DemandPrediction_TargetDate] CHECK ([TargetDate] >= [PredictionDate]),
    CONSTRAINT [CK_DemandPrediction_PredictedOccupancy] CHECK ([PredictedOccupancy] >= 0 AND [PredictedOccupancy] <= 100),
    CONSTRAINT [CK_DemandPrediction_PredictedRevenue] CHECK ([PredictedRevenue] >= 0),
    CONSTRAINT [CK_DemandPrediction_PredictedADR] CHECK ([PredictedADR] >= 0),
    CONSTRAINT [CK_DemandPrediction_ConfidenceScore] CHECK ([ConfidenceScore] >= 0 AND [ConfidenceScore] <= 100),
    CONSTRAINT [CK_DemandPrediction_ImplementationPriority] CHECK ([ImplementationPriority] IS NULL OR ([ImplementationPriority] >= 1 AND [ImplementationPriority] <= 5)),
    CONSTRAINT [CK_DemandPrediction_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_DemandPrediction_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for DemandPrediction table
GO
CREATE NONCLUSTERED INDEX [IX_DemandPrediction_HotelId] ON [Analytics].[DemandPrediction] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_DemandPrediction_PredictionDate] ON [Analytics].[DemandPrediction] ([PredictionDate]);
GO
CREATE NONCLUSTERED INDEX [IX_DemandPrediction_TargetDate] ON [Analytics].[DemandPrediction] ([TargetDate]);
GO
CREATE NONCLUSTERED INDEX [IX_DemandPrediction_PredictionType] ON [Analytics].[DemandPrediction] ([PredictionType]);
GO
CREATE NONCLUSTERED INDEX [IX_DemandPrediction_TimeHorizon] ON [Analytics].[DemandPrediction] ([TimeHorizon]);
GO
CREATE NONCLUSTERED INDEX [IX_DemandPrediction_DemandLevel] ON [Analytics].[DemandPrediction] ([DemandLevel]);
GO
CREATE NONCLUSTERED INDEX [IX_DemandPrediction_ConfidenceScore] ON [Analytics].[DemandPrediction] ([ConfidenceScore]);
GO
CREATE NONCLUSTERED INDEX [IX_DemandPrediction_ModelType] ON [Analytics].[DemandPrediction] ([ModelType]);
GO
CREATE NONCLUSTERED INDEX [IX_DemandPrediction_IsActive] ON [Analytics].[DemandPrediction] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_DemandPrediction_HotelId_TargetDate] ON [Analytics].[DemandPrediction] ([HotelId], [TargetDate]) WHERE [IsDeleted] = 0;
GO

