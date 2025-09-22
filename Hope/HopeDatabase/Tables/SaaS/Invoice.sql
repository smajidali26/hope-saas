-- Invoice table - Billing invoices for subscriptions
CREATE TABLE [SaaS].[Invoice] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [OrganizationId] UNIQUEIDENTIFIER NOT NULL,
    [SubscriptionId] UNIQUEIDENTIFIER NOT NULL,
    [InvoiceNumber] NVARCHAR(50) NOT NULL,
    [Status] INT NOT NULL DEFAULT 0,
    [IssueDate] DATE NOT NULL,
    [DueDate] DATE NOT NULL,
    [PaidDate] DATE NULL,
    [SubtotalAmount] DECIMAL(18,2) NOT NULL,
    [TaxAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [DiscountAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [TotalAmount] DECIMAL(18,2) NOT NULL,
    [Currency] NVARCHAR(3) NOT NULL DEFAULT 'USD',
    [PaymentMethod] NVARCHAR(50) NULL,
    [PaymentReference] NVARCHAR(255) NULL,
    [Notes] NVARCHAR(1000) NULL,
    [BillingPeriodStart] DATE NOT NULL,
    [BillingPeriodEnd] DATE NOT NULL,
    [TaxRate] DECIMAL(5,2) NOT NULL DEFAULT 0,
    [CreditAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_Invoice_Organization] FOREIGN KEY ([OrganizationId]) REFERENCES [SaaS].[Organization]([Id]),
    CONSTRAINT [FK_Invoice_Subscription] FOREIGN KEY ([SubscriptionId]) REFERENCES [SaaS].[Subscription]([Id]),
    CONSTRAINT [CK_Invoice_Status] CHECK ([Status] IN (0, 1, 2, 3, 4)),
    CONSTRAINT [CK_Invoice_SubtotalAmount] CHECK ([SubtotalAmount] >= 0),
    CONSTRAINT [CK_Invoice_TaxAmount] CHECK ([TaxAmount] >= 0),
    CONSTRAINT [CK_Invoice_DiscountAmount] CHECK ([DiscountAmount] >= 0),
    CONSTRAINT [CK_Invoice_TotalAmount] CHECK ([TotalAmount] >= 0),
    CONSTRAINT [CK_Invoice_TaxRate] CHECK ([TaxRate] >= 0 AND [TaxRate] <= 100),
    CONSTRAINT [CK_Invoice_CreditAmount] CHECK ([CreditAmount] >= 0),
    CONSTRAINT [CK_Invoice_IsDeleted] CHECK ([IsDeleted] IN (0, 1)),
    CONSTRAINT [UQ_Invoice_InvoiceNumber] UNIQUE ([InvoiceNumber])
);
GO

-- Indexes for Invoice table
CREATE UNIQUE NONCLUSTERED INDEX [IX_Invoice_InvoiceNumber] ON [SaaS].[Invoice] ([InvoiceNumber]);
GO
CREATE NONCLUSTERED INDEX [IX_Invoice_OrganizationId] ON [SaaS].[Invoice] ([OrganizationId]);
GO
CREATE NONCLUSTERED INDEX [IX_Invoice_SubscriptionId] ON [SaaS].[Invoice] ([SubscriptionId]);
GO
CREATE NONCLUSTERED INDEX [IX_Invoice_Status] ON [SaaS].[Invoice] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_Invoice_IssueDate] ON [SaaS].[Invoice] ([IssueDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Invoice_DueDate] ON [SaaS].[Invoice] ([DueDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Invoice_PaidDate] ON [SaaS].[Invoice] ([PaidDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Invoice_OrganizationId_Status] ON [SaaS].[Invoice] ([OrganizationId], [Status]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Invoice_Status_DueDate] ON [SaaS].[Invoice] ([Status], [DueDate]) WHERE [IsDeleted] = 0;
GO

