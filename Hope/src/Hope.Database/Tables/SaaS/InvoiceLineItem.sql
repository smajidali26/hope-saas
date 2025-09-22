-- InvoiceLineItem table - Individual line items on invoices
CREATE TABLE [SaaS].[InvoiceLineItem] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [InvoiceId] UNIQUEIDENTIFIER NOT NULL,
    [Description] NVARCHAR(500) NOT NULL,
    [Quantity] DECIMAL(10,2) NOT NULL DEFAULT 1,
    [UnitPrice] DECIMAL(18,2) NOT NULL,
    [LineTotal] DECIMAL(18,2) NOT NULL,
    [LineType] NVARCHAR(50) NOT NULL,
    [Period] NVARCHAR(100) NULL,
    [UsageRecordId] UNIQUEIDENTIFIER NULL,
    [SortOrder] INT NOT NULL DEFAULT 0,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_InvoiceLineItem_Invoice] FOREIGN KEY ([InvoiceId]) REFERENCES [SaaS].[Invoice]([Id]),
    CONSTRAINT [FK_InvoiceLineItem_UsageRecord] FOREIGN KEY ([UsageRecordId]) REFERENCES [SaaS].[UsageRecord]([Id]),
    CONSTRAINT [CK_InvoiceLineItem_Quantity] CHECK ([Quantity] >= 0),
    CONSTRAINT [CK_InvoiceLineItem_UnitPrice] CHECK ([UnitPrice] >= 0),
    CONSTRAINT [CK_InvoiceLineItem_LineTotal] CHECK ([LineTotal] >= 0),
    CONSTRAINT [CK_InvoiceLineItem_LineType] CHECK ([LineType] IN ('Subscription', 'Usage', 'Setup', 'Discount', 'Credit', 'Tax', 'Other')),
    CONSTRAINT [CK_InvoiceLineItem_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for InvoiceLineItem table
GO
CREATE NONCLUSTERED INDEX [IX_InvoiceLineItem_InvoiceId] ON [SaaS].[InvoiceLineItem] ([InvoiceId]);
GO
CREATE NONCLUSTERED INDEX [IX_InvoiceLineItem_LineType] ON [SaaS].[InvoiceLineItem] ([LineType]);
GO
CREATE NONCLUSTERED INDEX [IX_InvoiceLineItem_UsageRecordId] ON [SaaS].[InvoiceLineItem] ([UsageRecordId]);
GO
CREATE NONCLUSTERED INDEX [IX_InvoiceLineItem_InvoiceId_SortOrder] ON [SaaS].[InvoiceLineItem] ([InvoiceId], [SortOrder]) WHERE [IsDeleted] = 0;
GO

