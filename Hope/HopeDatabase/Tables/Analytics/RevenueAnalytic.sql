-- RevenueAnalytic table - Hotel revenue analysis and insights
CREATE TABLE [Analytics].[RevenueAnalytic] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [AnalysisDate] DATE NOT NULL,
    [AnalysisPeriod] NVARCHAR(20) NOT NULL,
    [RevenueType] NVARCHAR(50) NOT NULL,
    [RevenueSource] NVARCHAR(50) NOT NULL,
    [TotalRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [RoomRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [ServiceRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [EventRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [OtherRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [GrossRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [NetRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [DiscountAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [RefundAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [TaxAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Currency] NVARCHAR(3) NOT NULL DEFAULT 'USD',
    [ExchangeRate] DECIMAL(10,6) NULL,
    [BaseCurrencyRevenue] DECIMAL(18,2) NULL,
    [RevenuePerAvailableRoom] DECIMAL(18,2) NULL,
    [AverageRoomRate] DECIMAL(18,2) NULL,
    [RevenuePerOccupiedRoom] DECIMAL(18,2) NULL,
    [OccupancyRate] DECIMAL(5,2) NULL,
    [AverageDailyRate] DECIMAL(18,2) NULL,
    [RevenuePAR] DECIMAL(18,2) NULL,
    [TotalRoomNights] INT NULL,
    [OccupiedRoomNights] INT NULL,
    [AvailableRoomNights] INT NULL,
    [CompSetIndex] DECIMAL(5,2) NULL,
    [MarketPenetrationIndex] DECIMAL(5,2) NULL,
    [RevenueGenerationIndex] DECIMAL(5,2) NULL,
    [YearOverYearGrowth] DECIMAL(8,4) NULL,
    [MonthOverMonthGrowth] DECIMAL(8,4) NULL,
    [SeasonalIndex] DECIMAL(5,2) NULL,
    [BookingChannelMix] NVARCHAR(MAX) NULL,
    [SegmentMix] NVARCHAR(MAX) NULL,
    [GeographicMix] NVARCHAR(MAX) NULL,
    [LengthOfStayAverage] DECIMAL(4,2) NULL,
    [BookingLeadTimeAverage] INT NULL,
    [CancellationRate] DECIMAL(5,2) NULL,
    [NoShowRate] DECIMAL(5,2) NULL,
    [UpsellRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [CrossSellRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [RepeatGuestRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [NewGuestRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [CorporateRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [LeisureRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [GroupRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [OnlineRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [OfflineRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [DirectRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [OTARevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [PackageRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [PromoCodeRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [WalkInRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [AdvanceBookingRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [LastMinuteRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [WeekendRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [WeekdayRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [PeakSeasonRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [OffSeasonRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [HolidayRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [SpecialEventRevenue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [ForecastRevenue] DECIMAL(18,2) NULL,
    [BudgetRevenue] DECIMAL(18,2) NULL,
    [VarianceFromForecast] DECIMAL(18,2) NULL,
    [VarianceFromBudget] DECIMAL(18,2) NULL,
    [VariancePercentage] DECIMAL(8,4) NULL,
    [Confidence] DECIMAL(5,2) NULL,
    [TrendDirection] NVARCHAR(20) NULL,
    [TrendStrength] DECIMAL(5,2) NULL,
    [Seasonality] NVARCHAR(50) NULL,
    [CompetitorIndex] DECIMAL(5,2) NULL,
    [MarketShare] DECIMAL(5,2) NULL,
    [PricingOptimization] NVARCHAR(500) NULL,
    [RecommendedActions] NVARCHAR(MAX) NULL,
    [KeyInsights] NVARCHAR(MAX) NULL,
    [RiskFactors] NVARCHAR(1000) NULL,
    [Opportunities] NVARCHAR(1000) NULL,
    [DataQuality] DECIMAL(3,1) NULL,
    [CalculationMethod] NVARCHAR(100) NULL,
    [ModelVersion] NVARCHAR(20) NULL,
    [LastCalculated] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [NextUpdate] DATETIME2 NULL,
    [IsProjected] BIT NOT NULL DEFAULT 0,
    [IsAudited] BIT NOT NULL DEFAULT 0,
    [AuditedBy] UNIQUEIDENTIFIER NULL,
    [AuditDate] DATETIME2 NULL,
    [Notes] NVARCHAR(1000) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_RevenueAnalytic_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [CK_RevenueAnalytic_AnalysisPeriod] CHECK ([AnalysisPeriod] IN ('Daily', 'Weekly', 'Monthly', 'Quarterly', 'Yearly', 'Custom')),
    CONSTRAINT [CK_RevenueAnalytic_RevenueType] CHECK ([RevenueType] IN ('Actual', 'Forecast', 'Budget', 'Projected', 'Comparative')),
    CONSTRAINT [CK_RevenueAnalytic_RevenueSource] CHECK ([RevenueSource] IN ('Rooms', 'FoodBeverage', 'Events', 'Services', 'Amenities', 'Packages', 'Other', 'Total')),
    CONSTRAINT [CK_RevenueAnalytic_TotalRevenue] CHECK ([TotalRevenue] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_RoomRevenue] CHECK ([RoomRevenue] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_ServiceRevenue] CHECK ([ServiceRevenue] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_EventRevenue] CHECK ([EventRevenue] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_OtherRevenue] CHECK ([OtherRevenue] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_GrossRevenue] CHECK ([GrossRevenue] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_NetRevenue] CHECK ([NetRevenue] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_DiscountAmount] CHECK ([DiscountAmount] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_RefundAmount] CHECK ([RefundAmount] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_TaxAmount] CHECK ([TaxAmount] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_ExchangeRate] CHECK ([ExchangeRate] IS NULL OR [ExchangeRate] > 0),
    CONSTRAINT [CK_RevenueAnalytic_BaseCurrencyRevenue] CHECK ([BaseCurrencyRevenue] IS NULL OR [BaseCurrencyRevenue] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_RevenuePerAvailableRoom] CHECK ([RevenuePerAvailableRoom] IS NULL OR [RevenuePerAvailableRoom] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_AverageRoomRate] CHECK ([AverageRoomRate] IS NULL OR [AverageRoomRate] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_RevenuePerOccupiedRoom] CHECK ([RevenuePerOccupiedRoom] IS NULL OR [RevenuePerOccupiedRoom] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_OccupancyRate] CHECK ([OccupancyRate] IS NULL OR ([OccupancyRate] >= 0 AND [OccupancyRate] <= 100)),
    CONSTRAINT [CK_RevenueAnalytic_AverageDailyRate] CHECK ([AverageDailyRate] IS NULL OR [AverageDailyRate] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_RevenuePAR] CHECK ([RevenuePAR] IS NULL OR [RevenuePAR] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_TotalRoomNights] CHECK ([TotalRoomNights] IS NULL OR [TotalRoomNights] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_OccupiedRoomNights] CHECK ([OccupiedRoomNights] IS NULL OR [OccupiedRoomNights] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_AvailableRoomNights] CHECK ([AvailableRoomNights] IS NULL OR [AvailableRoomNights] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_CompSetIndex] CHECK ([CompSetIndex] IS NULL OR [CompSetIndex] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_MarketPenetrationIndex] CHECK ([MarketPenetrationIndex] IS NULL OR [MarketPenetrationIndex] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_RevenueGenerationIndex] CHECK ([RevenueGenerationIndex] IS NULL OR [RevenueGenerationIndex] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_SeasonalIndex] CHECK ([SeasonalIndex] IS NULL OR [SeasonalIndex] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_LengthOfStayAverage] CHECK ([LengthOfStayAverage] IS NULL OR [LengthOfStayAverage] > 0),
    CONSTRAINT [CK_RevenueAnalytic_BookingLeadTimeAverage] CHECK ([BookingLeadTimeAverage] IS NULL OR [BookingLeadTimeAverage] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_CancellationRate] CHECK ([CancellationRate] IS NULL OR ([CancellationRate] >= 0 AND [CancellationRate] <= 100)),
    CONSTRAINT [CK_RevenueAnalytic_NoShowRate] CHECK ([NoShowRate] IS NULL OR ([NoShowRate] >= 0 AND [NoShowRate] <= 100)),
    CONSTRAINT [CK_RevenueAnalytic_Confidence] CHECK ([Confidence] IS NULL OR ([Confidence] >= 0 AND [Confidence] <= 100)),
    CONSTRAINT [CK_RevenueAnalytic_TrendDirection] CHECK ([TrendDirection] IS NULL OR [TrendDirection] IN ('Up', 'Down', 'Stable', 'Volatile', 'Unknown')),
    CONSTRAINT [CK_RevenueAnalytic_TrendStrength] CHECK ([TrendStrength] IS NULL OR ([TrendStrength] >= 0 AND [TrendStrength] <= 100)),
    CONSTRAINT [CK_RevenueAnalytic_CompetitorIndex] CHECK ([CompetitorIndex] IS NULL OR [CompetitorIndex] >= 0),
    CONSTRAINT [CK_RevenueAnalytic_MarketShare] CHECK ([MarketShare] IS NULL OR ([MarketShare] >= 0 AND [MarketShare] <= 100)),
    CONSTRAINT [CK_RevenueAnalytic_DataQuality] CHECK ([DataQuality] IS NULL OR ([DataQuality] >= 0 AND [DataQuality] <= 10)),
    CONSTRAINT [CK_RevenueAnalytic_IsProjected] CHECK ([IsProjected] IN (0, 1)),
    CONSTRAINT [CK_RevenueAnalytic_IsAudited] CHECK ([IsAudited] IN (0, 1)),
    CONSTRAINT [CK_RevenueAnalytic_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for RevenueAnalytic table
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_HotelId] ON [Analytics].[RevenueAnalytic] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_AnalysisDate] ON [Analytics].[RevenueAnalytic] ([AnalysisDate]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_AnalysisPeriod] ON [Analytics].[RevenueAnalytic] ([AnalysisPeriod]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_RevenueType] ON [Analytics].[RevenueAnalytic] ([RevenueType]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_RevenueSource] ON [Analytics].[RevenueAnalytic] ([RevenueSource]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_TotalRevenue] ON [Analytics].[RevenueAnalytic] ([TotalRevenue]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_OccupancyRate] ON [Analytics].[RevenueAnalytic] ([OccupancyRate]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_AverageDailyRate] ON [Analytics].[RevenueAnalytic] ([AverageDailyRate]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_RevenuePerAvailableRoom] ON [Analytics].[RevenueAnalytic] ([RevenuePerAvailableRoom]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_YearOverYearGrowth] ON [Analytics].[RevenueAnalytic] ([YearOverYearGrowth]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_MonthOverMonthGrowth] ON [Analytics].[RevenueAnalytic] ([MonthOverMonthGrowth]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_TrendDirection] ON [Analytics].[RevenueAnalytic] ([TrendDirection]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_MarketShare] ON [Analytics].[RevenueAnalytic] ([MarketShare]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_IsProjected] ON [Analytics].[RevenueAnalytic] ([IsProjected]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_IsAudited] ON [Analytics].[RevenueAnalytic] ([IsAudited]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_LastCalculated] ON [Analytics].[RevenueAnalytic] ([LastCalculated]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_NextUpdate] ON [Analytics].[RevenueAnalytic] ([NextUpdate]);
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_HotelId_AnalysisDate] ON [Analytics].[RevenueAnalytic] ([HotelId], [AnalysisDate]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_RevenueType_AnalysisPeriod] ON [Analytics].[RevenueAnalytic] ([RevenueType], [AnalysisPeriod]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_AnalysisDate_TotalRevenue] ON [Analytics].[RevenueAnalytic] ([AnalysisDate], [TotalRevenue]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_RevenueAnalytic_HotelId_RevenueType_AnalysisDate] ON [Analytics].[RevenueAnalytic] ([HotelId], [RevenueType], [AnalysisDate]) WHERE [IsDeleted] = 0;
GO

