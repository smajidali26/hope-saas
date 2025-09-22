-- Subscription table - Organization subscriptions to plans
CREATE TABLE [SaaS].[Subscription] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [OrganizationId] UNIQUEIDENTIFIER NOT NULL,
    [SubscriptionPlanId] UNIQUEIDENTIFIER NOT NULL,
    [Status] INT NOT NULL DEFAULT 1,
    [StartDate] DATE NOT NULL,
    [EndDate] DATE NULL,
    [TrialStartDate] DATE NULL,
    [TrialEndDate] DATE NULL,
    [IsInTrial] BIT NOT NULL DEFAULT 0,
    [AutoRenew] BIT NOT NULL DEFAULT 1,
    [PaymentStatus] INT NOT NULL DEFAULT 0,
    [LastPaymentDate] DATE NULL,
    [NextBillingDate] DATE NULL,
    [BillingEmail] NVARCHAR(320) NULL,
    [PaymentMethod] NVARCHAR(50) NULL,
    [DiscountPercentage] DECIMAL(5,2) NOT NULL DEFAULT 0,
    [DiscountAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [CancellationDate] DATE NULL,
    [CancellationReason] NVARCHAR(500) NULL,
    [CancelledBy] UNIQUEIDENTIFIER NULL,
    [Notes] NVARCHAR(1000) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_Subscription_Organization] FOREIGN KEY ([OrganizationId]) REFERENCES [SaaS].[Organization]([Id]),
    CONSTRAINT [FK_Subscription_SubscriptionPlan] FOREIGN KEY ([SubscriptionPlanId]) REFERENCES [SaaS].[SubscriptionPlan]([Id]),
    CONSTRAINT [CK_Subscription_Status] CHECK ([Status] IN (0, 1, 2, 3, 4)),
    CONSTRAINT [CK_Subscription_PaymentStatus] CHECK ([PaymentStatus] IN (0, 1, 2, 3, 4)),
    CONSTRAINT [CK_Subscription_IsInTrial] CHECK ([IsInTrial] IN (0, 1)),
    CONSTRAINT [CK_Subscription_AutoRenew] CHECK ([AutoRenew] IN (0, 1)),
    CONSTRAINT [CK_Subscription_DiscountPercentage] CHECK ([DiscountPercentage] >= 0 AND [DiscountPercentage] <= 100),
    CONSTRAINT [CK_Subscription_DiscountAmount] CHECK ([DiscountAmount] >= 0),
    CONSTRAINT [CK_Subscription_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for Subscription table
GO
CREATE NONCLUSTERED INDEX [IX_Subscription_OrganizationId] ON [SaaS].[Subscription] ([OrganizationId]);
GO
CREATE NONCLUSTERED INDEX [IX_Subscription_SubscriptionPlanId] ON [SaaS].[Subscription] ([SubscriptionPlanId]);
GO
CREATE NONCLUSTERED INDEX [IX_Subscription_Status] ON [SaaS].[Subscription] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_Subscription_PaymentStatus] ON [SaaS].[Subscription] ([PaymentStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_Subscription_NextBillingDate] ON [SaaS].[Subscription] ([NextBillingDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Subscription_TrialEndDate] ON [SaaS].[Subscription] ([TrialEndDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Subscription_OrganizationId_Status] ON [SaaS].[Subscription] ([OrganizationId], [Status]) WHERE [IsDeleted] = 0;
GO

