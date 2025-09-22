-- GuestAnalytic table - Guest behavior and preference analytics
CREATE TABLE [Analytics].[GuestAnalytic] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [GuestId] UNIQUEIDENTIFIER NOT NULL,
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [AnalysisDate] DATE NOT NULL,
    [AnalysisType] NVARCHAR(50) NOT NULL,
    [MetricName] NVARCHAR(100) NOT NULL,
    [MetricValue] DECIMAL(18,4) NOT NULL,
    [MetricUnit] NVARCHAR(20) NULL,
    [TimeGranularity] NVARCHAR(20) NOT NULL,
    [DataSource] NVARCHAR(50) NOT NULL,
    [CalculationMethod] NVARCHAR(100) NULL,
    [TotalStays] INT NULL,
    [TotalNights] INT NULL,
    [TotalSpent] DECIMAL(18,2) NULL,
    [AverageStayDuration] DECIMAL(4,1) NULL,
    [AverageSpendPerStay] DECIMAL(18,2) NULL,
    [AverageSpendPerNight] DECIMAL(18,2) NULL,
    [PreferredRoomType] NVARCHAR(100) NULL,
    [PreferredSeasonality] NVARCHAR(50) NULL,
    [BookingLeadTime] INT NULL,
    [CancellationRate] DECIMAL(5,2) NULL,
    [NoShowRate] DECIMAL(5,2) NULL,
    [LoyaltyScore] DECIMAL(5,2) NULL,
    [SatisfactionScore] DECIMAL(3,1) NULL,
    [RecommendationScore] INT NULL,
    [ComplaintCount] INT NULL,
    [ComplimentCount] INT NULL,
    [ServiceUsageRate] DECIMAL(5,2) NULL,
    [RepeatGuestProbability] DECIMAL(5,2) NULL,
    [UpgradeAcceptanceRate] DECIMAL(5,2) NULL,
    [SeasonalPreference] NVARCHAR(200) NULL,
    [BookingChannelPreference] NVARCHAR(100) NULL,
    [CommunicationPreference] NVARCHAR(100) NULL,
    [PriceSensitivity] NVARCHAR(20) NULL,
    [ServicePreferences] NVARCHAR(MAX) NULL,
    [BehaviorSegment] NVARCHAR(50) NULL,
    [ValueSegment] NVARCHAR(50) NULL,
    [RiskSegment] NVARCHAR(50) NULL,
    [LifecycleStage] NVARCHAR(50) NULL,
    [ChurnRisk] DECIMAL(5,2) NULL,
    [ChurnPredictionDate] DATE NULL,
    [LifetimeValue] DECIMAL(18,2) NULL,
    [PredictedLifetimeValue] DECIMAL(18,2) NULL,
    [NextVisitProbability] DECIMAL(5,2) NULL,
    [NextVisitPredictionDate] DATE NULL,
    [RecommendedOffers] NVARCHAR(MAX) NULL,
    [PersonalizationTags] NVARCHAR(MAX) NULL,
    [MarketingSegments] NVARCHAR(500) NULL,
    [EngagementScore] DECIMAL(5,2) NULL,
    [DigitalEngagement] DECIMAL(5,2) NULL,
    [SocialMediaActivity] NVARCHAR(200) NULL,
    [ReviewActivityScore] DECIMAL(5,2) NULL,
    [InfluencerScore] DECIMAL(5,2) NULL,
    [CompetitorActivity] NVARCHAR(500) NULL,
    [TrendingBehaviors] NVARCHAR(MAX) NULL,
    [AnomalyFlags] NVARCHAR(500) NULL,
    [DataQualityScore] DECIMAL(3,1) NULL,
    [ConfidenceLevel] DECIMAL(5,2) NULL,
    [LastUpdatedBy] NVARCHAR(100) NULL,
    [ModelVersion] NVARCHAR(20) NULL,
    [CalculationTimestamp] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [ExpiryDate] DATE NULL,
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
    
    CONSTRAINT [FK_GuestAnalytic_Guest] FOREIGN KEY ([GuestId]) REFERENCES [Core].[Guest]([Id]),
    CONSTRAINT [FK_GuestAnalytic_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [CK_GuestAnalytic_AnalysisType] CHECK ([AnalysisType] IN ('Behavior', 'Preference', 'Satisfaction', 'Loyalty', 'Segmentation', 'Prediction', 'Engagement', 'Value', 'Risk', 'Trend')),
    CONSTRAINT [CK_GuestAnalytic_TimeGranularity] CHECK ([TimeGranularity] IN ('Daily', 'Weekly', 'Monthly', 'Quarterly', 'Yearly', 'Custom')),
    CONSTRAINT [CK_GuestAnalytic_DataSource] CHECK ([DataSource] IN ('Reservations', 'Surveys', 'Reviews', 'Services', 'Payments', 'Website', 'Mobile', 'Social', 'External', 'Combined')),
    CONSTRAINT [CK_GuestAnalytic_MetricValue] CHECK ([MetricValue] >= 0),
    CONSTRAINT [CK_GuestAnalytic_TotalStays] CHECK ([TotalStays] IS NULL OR [TotalStays] >= 0),
    CONSTRAINT [CK_GuestAnalytic_TotalNights] CHECK ([TotalNights] IS NULL OR [TotalNights] >= 0),
    CONSTRAINT [CK_GuestAnalytic_TotalSpent] CHECK ([TotalSpent] IS NULL OR [TotalSpent] >= 0),
    CONSTRAINT [CK_GuestAnalytic_AverageStayDuration] CHECK ([AverageStayDuration] IS NULL OR [AverageStayDuration] > 0),
    CONSTRAINT [CK_GuestAnalytic_AverageSpendPerStay] CHECK ([AverageSpendPerStay] IS NULL OR [AverageSpendPerStay] >= 0),
    CONSTRAINT [CK_GuestAnalytic_AverageSpendPerNight] CHECK ([AverageSpendPerNight] IS NULL OR [AverageSpendPerNight] >= 0),
    CONSTRAINT [CK_GuestAnalytic_BookingLeadTime] CHECK ([BookingLeadTime] IS NULL OR [BookingLeadTime] >= 0),
    CONSTRAINT [CK_GuestAnalytic_CancellationRate] CHECK ([CancellationRate] IS NULL OR ([CancellationRate] >= 0 AND [CancellationRate] <= 100)),
    CONSTRAINT [CK_GuestAnalytic_NoShowRate] CHECK ([NoShowRate] IS NULL OR ([NoShowRate] >= 0 AND [NoShowRate] <= 100)),
    CONSTRAINT [CK_GuestAnalytic_LoyaltyScore] CHECK ([LoyaltyScore] IS NULL OR ([LoyaltyScore] >= 0 AND [LoyaltyScore] <= 100)),
    CONSTRAINT [CK_GuestAnalytic_SatisfactionScore] CHECK ([SatisfactionScore] IS NULL OR ([SatisfactionScore] >= 0 AND [SatisfactionScore] <= 10)),
    CONSTRAINT [CK_GuestAnalytic_RecommendationScore] CHECK ([RecommendationScore] IS NULL OR ([RecommendationScore] >= 0 AND [RecommendationScore] <= 10)),
    CONSTRAINT [CK_GuestAnalytic_ComplaintCount] CHECK ([ComplaintCount] IS NULL OR [ComplaintCount] >= 0),
    CONSTRAINT [CK_GuestAnalytic_ComplimentCount] CHECK ([ComplimentCount] IS NULL OR [ComplimentCount] >= 0),
    CONSTRAINT [CK_GuestAnalytic_ServiceUsageRate] CHECK ([ServiceUsageRate] IS NULL OR ([ServiceUsageRate] >= 0 AND [ServiceUsageRate] <= 100)),
    CONSTRAINT [CK_GuestAnalytic_RepeatGuestProbability] CHECK ([RepeatGuestProbability] IS NULL OR ([RepeatGuestProbability] >= 0 AND [RepeatGuestProbability] <= 100)),
    CONSTRAINT [CK_GuestAnalytic_UpgradeAcceptanceRate] CHECK ([UpgradeAcceptanceRate] IS NULL OR ([UpgradeAcceptanceRate] >= 0 AND [UpgradeAcceptanceRate] <= 100)),
    CONSTRAINT [CK_GuestAnalytic_PriceSensitivity] CHECK ([PriceSensitivity] IS NULL OR [PriceSensitivity] IN ('Low', 'Medium', 'High', 'VeryHigh')),
    CONSTRAINT [CK_GuestAnalytic_BehaviorSegment] CHECK ([BehaviorSegment] IS NULL OR [BehaviorSegment] IN ('Frequent', 'Occasional', 'First-time', 'VIP', 'Business', 'Leisure', 'Mixed')),
    CONSTRAINT [CK_GuestAnalytic_ValueSegment] CHECK ([ValueSegment] IS NULL OR [ValueSegment] IN ('High', 'Medium', 'Low', 'Premium', 'Economy')),
    CONSTRAINT [CK_GuestAnalytic_RiskSegment] CHECK ([RiskSegment] IS NULL OR [RiskSegment] IN ('Low', 'Medium', 'High', 'Critical')),
    CONSTRAINT [CK_GuestAnalytic_LifecycleStage] CHECK ([LifecycleStage] IS NULL OR [LifecycleStage] IN ('New', 'Growing', 'Mature', 'Declining', 'Churned', 'Reactivated')),
    CONSTRAINT [CK_GuestAnalytic_ChurnRisk] CHECK ([ChurnRisk] IS NULL OR ([ChurnRisk] >= 0 AND [ChurnRisk] <= 100)),
    CONSTRAINT [CK_GuestAnalytic_LifetimeValue] CHECK ([LifetimeValue] IS NULL OR [LifetimeValue] >= 0),
    CONSTRAINT [CK_GuestAnalytic_PredictedLifetimeValue] CHECK ([PredictedLifetimeValue] IS NULL OR [PredictedLifetimeValue] >= 0),
    CONSTRAINT [CK_GuestAnalytic_NextVisitProbability] CHECK ([NextVisitProbability] IS NULL OR ([NextVisitProbability] >= 0 AND [NextVisitProbability] <= 100)),
    CONSTRAINT [CK_GuestAnalytic_EngagementScore] CHECK ([EngagementScore] IS NULL OR ([EngagementScore] >= 0 AND [EngagementScore] <= 100)),
    CONSTRAINT [CK_GuestAnalytic_DigitalEngagement] CHECK ([DigitalEngagement] IS NULL OR ([DigitalEngagement] >= 0 AND [DigitalEngagement] <= 100)),
    CONSTRAINT [CK_GuestAnalytic_ReviewActivityScore] CHECK ([ReviewActivityScore] IS NULL OR ([ReviewActivityScore] >= 0 AND [ReviewActivityScore] <= 100)),
    CONSTRAINT [CK_GuestAnalytic_InfluencerScore] CHECK ([InfluencerScore] IS NULL OR ([InfluencerScore] >= 0 AND [InfluencerScore] <= 100)),
    CONSTRAINT [CK_GuestAnalytic_DataQualityScore] CHECK ([DataQualityScore] IS NULL OR ([DataQualityScore] >= 0 AND [DataQualityScore] <= 10)),
    CONSTRAINT [CK_GuestAnalytic_ConfidenceLevel] CHECK ([ConfidenceLevel] IS NULL OR ([ConfidenceLevel] >= 0 AND [ConfidenceLevel] <= 100)),
    CONSTRAINT [CK_GuestAnalytic_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_GuestAnalytic_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for GuestAnalytic table
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_GuestId] ON [Analytics].[GuestAnalytic] ([GuestId]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_HotelId] ON [Analytics].[GuestAnalytic] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_AnalysisDate] ON [Analytics].[GuestAnalytic] ([AnalysisDate]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_AnalysisType] ON [Analytics].[GuestAnalytic] ([AnalysisType]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_MetricName] ON [Analytics].[GuestAnalytic] ([MetricName]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_TimeGranularity] ON [Analytics].[GuestAnalytic] ([TimeGranularity]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_DataSource] ON [Analytics].[GuestAnalytic] ([DataSource]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_BehaviorSegment] ON [Analytics].[GuestAnalytic] ([BehaviorSegment]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_ValueSegment] ON [Analytics].[GuestAnalytic] ([ValueSegment]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_RiskSegment] ON [Analytics].[GuestAnalytic] ([RiskSegment]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_LifecycleStage] ON [Analytics].[GuestAnalytic] ([LifecycleStage]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_ChurnRisk] ON [Analytics].[GuestAnalytic] ([ChurnRisk]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_LoyaltyScore] ON [Analytics].[GuestAnalytic] ([LoyaltyScore]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_SatisfactionScore] ON [Analytics].[GuestAnalytic] ([SatisfactionScore]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_LifetimeValue] ON [Analytics].[GuestAnalytic] ([LifetimeValue]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_EngagementScore] ON [Analytics].[GuestAnalytic] ([EngagementScore]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_NextVisitPredictionDate] ON [Analytics].[GuestAnalytic] ([NextVisitPredictionDate]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_ChurnPredictionDate] ON [Analytics].[GuestAnalytic] ([ChurnPredictionDate]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_ExpiryDate] ON [Analytics].[GuestAnalytic] ([ExpiryDate]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_IsActive] ON [Analytics].[GuestAnalytic] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_GuestId_AnalysisType] ON [Analytics].[GuestAnalytic] ([GuestId], [AnalysisType]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_HotelId_AnalysisDate] ON [Analytics].[GuestAnalytic] ([HotelId], [AnalysisDate]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_AnalysisType_MetricName] ON [Analytics].[GuestAnalytic] ([AnalysisType], [MetricName]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_GuestAnalytic_ValueSegment_LoyaltyScore] ON [Analytics].[GuestAnalytic] ([ValueSegment], [LoyaltyScore]) WHERE [IsDeleted] = 0 AND [IsActive] = 1;
GO


