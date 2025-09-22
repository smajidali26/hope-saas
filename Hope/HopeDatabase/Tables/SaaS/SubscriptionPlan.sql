-- SubscriptionPlan table - Available subscription plans for organizations
CREATE TABLE [SaaS].[SubscriptionPlan] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [Name] NVARCHAR(100) NOT NULL,
    [DisplayName] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [BillingPeriod] INT NOT NULL DEFAULT 1,
    [Price] DECIMAL(18,2) NOT NULL,
    [Currency] NVARCHAR(3) NOT NULL DEFAULT 'USD',
    [TrialPeriodDays] INT NULL,
    [MaxHotels] INT NULL,
    [MaxRooms] INT NULL,
    [MaxUsers] INT NULL,
    [MaxEvents] INT NULL,
    [Features] NVARCHAR(MAX) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [IsPublic] BIT NOT NULL DEFAULT 1,
    [SortOrder] INT NOT NULL DEFAULT 0,
    [SetupFee] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [CancellationPolicy] NVARCHAR(1000) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [CK_SubscriptionPlan_BillingPeriod] CHECK ([BillingPeriod] IN (1, 3, 6, 12)),
    CONSTRAINT [CK_SubscriptionPlan_Price] CHECK ([Price] >= 0),
    CONSTRAINT [CK_SubscriptionPlan_SetupFee] CHECK ([SetupFee] >= 0),
    CONSTRAINT [CK_SubscriptionPlan_TrialPeriodDays] CHECK ([TrialPeriodDays] IS NULL OR [TrialPeriodDays] >= 0),
    CONSTRAINT [CK_SubscriptionPlan_MaxHotels] CHECK ([MaxHotels] IS NULL OR [MaxHotels] > 0),
    CONSTRAINT [CK_SubscriptionPlan_MaxRooms] CHECK ([MaxRooms] IS NULL OR [MaxRooms] > 0),
    CONSTRAINT [CK_SubscriptionPlan_MaxUsers] CHECK ([MaxUsers] IS NULL OR [MaxUsers] > 0),
    CONSTRAINT [CK_SubscriptionPlan_MaxEvents] CHECK ([MaxEvents] IS NULL OR [MaxEvents] > 0),
    CONSTRAINT [CK_SubscriptionPlan_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_SubscriptionPlan_IsPublic] CHECK ([IsPublic] IN (0, 1)),
    CONSTRAINT [CK_SubscriptionPlan_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Create unique constraint separately to avoid WHERE clause syntax issues
CREATE UNIQUE NONCLUSTERED INDEX [UQ_SubscriptionPlan_Name] ON [SaaS].[SubscriptionPlan] ([Name]) WHERE [IsDeleted] = 0;
GO

-- Indexes for SubscriptionPlan table
CREATE NONCLUSTERED INDEX [IX_SubscriptionPlan_IsActive] ON [SaaS].[SubscriptionPlan] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_SubscriptionPlan_IsPublic] ON [SaaS].[SubscriptionPlan] ([IsPublic]);
GO
CREATE NONCLUSTERED INDEX [IX_SubscriptionPlan_Price] ON [SaaS].[SubscriptionPlan] ([Price]);
GO
CREATE NONCLUSTERED INDEX [IX_SubscriptionPlan_SortOrder] ON [SaaS].[SubscriptionPlan] ([SortOrder]);
GO
CREATE NONCLUSTERED INDEX [IX_SubscriptionPlan_IsPublic_SortOrder] ON [SaaS].[SubscriptionPlan] ([IsPublic], [SortOrder]) WHERE [IsDeleted] = 0 AND [IsActive] = 1;
GO
