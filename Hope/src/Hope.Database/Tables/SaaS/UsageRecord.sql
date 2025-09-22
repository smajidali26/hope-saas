-- UsageRecord table - Usage tracking for billing purposes
CREATE TABLE [SaaS].[UsageRecord] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [OrganizationId] UNIQUEIDENTIFIER NOT NULL,
    [SubscriptionId] UNIQUEIDENTIFIER NOT NULL,
    [MetricType] NVARCHAR(50) NOT NULL,
    [MetricValue] DECIMAL(18,4) NOT NULL,
    [RecordDate] DATE NOT NULL,
    [BillingPeriodStart] DATE NOT NULL,
    [BillingPeriodEnd] DATE NOT NULL,
    [UnitOfMeasure] NVARCHAR(20) NOT NULL,
    [RatePerUnit] DECIMAL(18,4) NOT NULL DEFAULT 0,
    [TotalCost] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [IsProcessed] BIT NOT NULL DEFAULT 0,
    [ProcessedAt] DATETIME2 NULL,
    [InvoiceId] UNIQUEIDENTIFIER NULL,
    [Notes] NVARCHAR(500) NULL,
    [Source] NVARCHAR(100) NULL,
    [RawData] NVARCHAR(MAX) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_UsageRecord_Organization] FOREIGN KEY ([OrganizationId]) REFERENCES [SaaS].[Organization]([Id]),
    CONSTRAINT [FK_UsageRecord_Subscription] FOREIGN KEY ([SubscriptionId]) REFERENCES [SaaS].[Subscription]([Id]),
    CONSTRAINT [FK_UsageRecord_Invoice] FOREIGN KEY ([InvoiceId]) REFERENCES [SaaS].[Invoice]([Id]),
    CONSTRAINT [CK_UsageRecord_MetricType] CHECK ([MetricType] IN ('Rooms', 'Users', 'Events', 'ApiCalls', 'Storage', 'Bandwidth', 'Other')),
    CONSTRAINT [CK_UsageRecord_MetricValue] CHECK ([MetricValue] >= 0),
    CONSTRAINT [CK_UsageRecord_RatePerUnit] CHECK ([RatePerUnit] >= 0),
    CONSTRAINT [CK_UsageRecord_TotalCost] CHECK ([TotalCost] >= 0),
    CONSTRAINT [CK_UsageRecord_IsProcessed] CHECK ([IsProcessed] IN (0, 1)),
    CONSTRAINT [CK_UsageRecord_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for UsageRecord table
GO
CREATE NONCLUSTERED INDEX [IX_UsageRecord_OrganizationId] ON [SaaS].[UsageRecord] ([OrganizationId]);
GO
CREATE NONCLUSTERED INDEX [IX_UsageRecord_SubscriptionId] ON [SaaS].[UsageRecord] ([SubscriptionId]);
GO
CREATE NONCLUSTERED INDEX [IX_UsageRecord_MetricType] ON [SaaS].[UsageRecord] ([MetricType]);
GO
CREATE NONCLUSTERED INDEX [IX_UsageRecord_RecordDate] ON [SaaS].[UsageRecord] ([RecordDate]);
GO
CREATE NONCLUSTERED INDEX [IX_UsageRecord_BillingPeriodStart] ON [SaaS].[UsageRecord] ([BillingPeriodStart]);
GO
CREATE NONCLUSTERED INDEX [IX_UsageRecord_BillingPeriodEnd] ON [SaaS].[UsageRecord] ([BillingPeriodEnd]);
GO
CREATE NONCLUSTERED INDEX [IX_UsageRecord_IsProcessed] ON [SaaS].[UsageRecord] ([IsProcessed]);
GO
CREATE NONCLUSTERED INDEX [IX_UsageRecord_InvoiceId] ON [SaaS].[UsageRecord] ([InvoiceId]);
GO
CREATE NONCLUSTERED INDEX [IX_UsageRecord_OrganizationId_MetricType_RecordDate] ON [SaaS].[UsageRecord] ([OrganizationId], [MetricType], [RecordDate]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_UsageRecord_IsProcessed_BillingPeriodEnd] ON [SaaS].[UsageRecord] ([IsProcessed], [BillingPeriodEnd]) WHERE [IsDeleted] = 0;
GO

