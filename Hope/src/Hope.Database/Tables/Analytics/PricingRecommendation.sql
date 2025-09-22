-- PricingRecommendation table - AI-driven pricing recommendations
CREATE TABLE [Analytics].[PricingRecommendation] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [RoomTypeId] UNIQUEIDENTIFIER NULL,
    [RecommendationDate] DATE NOT NULL,
    [TargetDate] DATE NOT NULL,
    [CurrentPrice] DECIMAL(18,2) NOT NULL,
    [RecommendedPrice] DECIMAL(18,2) NOT NULL,
    [PriceChange] DECIMAL(18,2) NOT NULL,
    [PriceChangePercentage] DECIMAL(8,4) NOT NULL,
    [RecommendationType] NVARCHAR(50) NOT NULL,
    [ConfidenceLevel] DECIMAL(5,2) NOT NULL,
    [ExpectedOccupancyChange] DECIMAL(8,4) NULL,
    [ExpectedRevenueChange] DECIMAL(18,2) NULL,
    [ExpectedROI] DECIMAL(18,2) NULL,
    [MarketPosition] NVARCHAR(50) NULL,
    [CompetitorPricing] DECIMAL(18,2) NULL,
    [DemandForecast] DECIMAL(5,2) NULL,
    [SeasonalFactor] DECIMAL(5,2) NULL,
    [EventImpact] NVARCHAR(500) NULL,
    [BookingPace] DECIMAL(5,2) NULL,
    [InventoryLevel] INT NULL,
    [HistoricalPerformance] NVARCHAR(MAX) NULL,
    [PriceElasticity] DECIMAL(8,4) NULL,
    [SegmentAnalysis] NVARCHAR(MAX) NULL,
    [ChannelStrategy] NVARCHAR(MAX) NULL,
    [RevenueOptimization] NVARCHAR(1000) NULL,
    [RiskAssessment] NVARCHAR(1000) NULL,
    [ImplementationTimeline] NVARCHAR(200) NULL,
    [MonitoringRequirements] NVARCHAR(500) NULL,
    [SuccessMetrics] NVARCHAR(500) NULL,
    [ContingencyPlans] NVARCHAR(1000) NULL,
    [AutoImplementationEligible] BIT NOT NULL DEFAULT 0,
    [ImplementationStatus] NVARCHAR(50) NULL,
    [ImplementationDate] DATETIME2 NULL,
    [ActualResults] NVARCHAR(MAX) NULL,
    [PerformanceScore] DECIMAL(5,2) NULL,
    [AccuracyScore] DECIMAL(5,2) NULL,
    [ModelVersion] NVARCHAR(20) NULL,
    [DataSources] NVARCHAR(500) NULL,
    [ExternalFactors] NVARCHAR(1000) NULL,
    [ValidationDate] DATETIME2 NULL,
    [ValidatedBy] UNIQUEIDENTIFIER NULL,
    [ApprovalRequired] BIT NOT NULL DEFAULT 0,
    [ApprovedBy] UNIQUEIDENTIFIER NULL,
    [ApprovalDate] DATETIME2 NULL,
    [RejectionReason] NVARCHAR(500) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [ExpiryDate] DATE NULL,
    [Priority] INT NOT NULL DEFAULT 2,
    [Notes] NVARCHAR(1000) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_PricingRecommendation_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [FK_PricingRecommendation_RoomType] FOREIGN KEY ([RoomTypeId]) REFERENCES [Core].[RoomType]([Id]),
    CONSTRAINT [CK_PricingRecommendation_RecommendationType] CHECK ([RecommendationType] IN ('Increase', 'Decrease', 'Maintain', 'Dynamic', 'Promotional', 'Competitive')),
    CONSTRAINT [CK_PricingRecommendation_MarketPosition] CHECK ([MarketPosition] IS NULL OR [MarketPosition] IN ('Premium', 'Competitive', 'Value', 'Economy', 'Luxury')),
    CONSTRAINT [CK_PricingRecommendation_ImplementationStatus] CHECK ([ImplementationStatus] IS NULL OR [ImplementationStatus] IN ('Pending', 'Approved', 'Implemented', 'Rejected', 'Expired')),
    CONSTRAINT [CK_PricingRecommendation_TargetDate] CHECK ([TargetDate] >= [RecommendationDate]),
    CONSTRAINT [CK_PricingRecommendation_CurrentPrice] CHECK ([CurrentPrice] > 0),
    CONSTRAINT [CK_PricingRecommendation_RecommendedPrice] CHECK ([RecommendedPrice] > 0),
    CONSTRAINT [CK_PricingRecommendation_ConfidenceLevel] CHECK ([ConfidenceLevel] >= 0 AND [ConfidenceLevel] <= 100),
    CONSTRAINT [CK_PricingRecommendation_Priority] CHECK ([Priority] >= 1 AND [Priority] <= 5),
    CONSTRAINT [CK_PricingRecommendation_AutoImplementationEligible] CHECK ([AutoImplementationEligible] IN (0, 1)),
    CONSTRAINT [CK_PricingRecommendation_ApprovalRequired] CHECK ([ApprovalRequired] IN (0, 1)),
    CONSTRAINT [CK_PricingRecommendation_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_PricingRecommendation_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for PricingRecommendation table
GO
CREATE NONCLUSTERED INDEX [IX_PricingRecommendation_HotelId] ON [Analytics].[PricingRecommendation] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_PricingRecommendation_RoomTypeId] ON [Analytics].[PricingRecommendation] ([RoomTypeId]);
GO
CREATE NONCLUSTERED INDEX [IX_PricingRecommendation_RecommendationDate] ON [Analytics].[PricingRecommendation] ([RecommendationDate]);
GO
CREATE NONCLUSTERED INDEX [IX_PricingRecommendation_TargetDate] ON [Analytics].[PricingRecommendation] ([TargetDate]);
GO
CREATE NONCLUSTERED INDEX [IX_PricingRecommendation_RecommendationType] ON [Analytics].[PricingRecommendation] ([RecommendationType]);
GO
CREATE NONCLUSTERED INDEX [IX_PricingRecommendation_ConfidenceLevel] ON [Analytics].[PricingRecommendation] ([ConfidenceLevel]);
GO
CREATE NONCLUSTERED INDEX [IX_PricingRecommendation_ImplementationStatus] ON [Analytics].[PricingRecommendation] ([ImplementationStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_PricingRecommendation_Priority] ON [Analytics].[PricingRecommendation] ([Priority]);
GO
CREATE NONCLUSTERED INDEX [IX_PricingRecommendation_IsActive] ON [Analytics].[PricingRecommendation] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_PricingRecommendation_HotelId_TargetDate] ON [Analytics].[PricingRecommendation] ([HotelId], [TargetDate]) WHERE [IsDeleted] = 0;
GO

