-- EventPayment table - Payment transactions for events
CREATE TABLE [Events].[EventPayment] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [EventId] UNIQUEIDENTIFIER NOT NULL,
    [PaymentType] INT NOT NULL,
    [PaymentMethod] INT NOT NULL,
    [Amount] DECIMAL(18,2) NOT NULL,
    [Currency] NVARCHAR(3) NOT NULL DEFAULT 'USD',
    [PaymentStatus] INT NOT NULL DEFAULT 1,
    [PaymentDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [DueDate] DATE NULL,
    [ProcessedDate] DATETIME2 NULL,
    [TransactionId] NVARCHAR(100) NULL,
    [PaymentReference] NVARCHAR(255) NULL,
    [AuthorizationCode] NVARCHAR(50) NULL,
    [PaymentGateway] NVARCHAR(50) NULL,
    [GatewayTransactionId] NVARCHAR(100) NULL,
    [GatewayResponse] NVARCHAR(MAX) NULL,
    [CardLast4Digits] NVARCHAR(4) NULL,
    [CardType] NVARCHAR(50) NULL,
    [CardHolderName] NVARCHAR(200) NULL,
    [BillingAddress] NVARCHAR(500) NULL,
    [TaxAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [FeeAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [NetAmount] DECIMAL(18,2) NOT NULL,
    [DiscountAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [DiscountCode] NVARCHAR(50) NULL,
    [DiscountPercentage] DECIMAL(5,2) NOT NULL DEFAULT 0,
    [RefundAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [RefundDate] DATETIME2 NULL,
    [RefundReason] NVARCHAR(500) NULL,
    [RefundReference] NVARCHAR(100) NULL,
    [RefundProcessedBy] UNIQUEIDENTIFIER NULL,
    [IsPartialRefund] BIT NOT NULL DEFAULT 0,
    [ChargebackAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [ChargebackDate] DATETIME2 NULL,
    [ChargebackReason] NVARCHAR(500) NULL,
    [DisputeStatus] INT NOT NULL DEFAULT 0,
    [ProcessedBy] UNIQUEIDENTIFIER NOT NULL,
    [ApprovedBy] UNIQUEIDENTIFIER NULL,
    [ApprovalDate] DATETIME2 NULL,
    [Notes] NVARCHAR(1000) NULL,
    [InternalNotes] NVARCHAR(1000) NULL,
    [FailureReason] NVARCHAR(500) NULL,
    [RetryCount] INT NOT NULL DEFAULT 0,
    [LastRetryDate] DATETIME2 NULL,
    [NextRetryDate] DATETIME2 NULL,
    [IsRecurring] BIT NOT NULL DEFAULT 0,
    [RecurringSchedule] NVARCHAR(200) NULL,
    [NextPaymentDate] DATE NULL,
    [InstallmentNumber] INT NULL,
    [TotalInstallments] INT NULL,
    [PaymentPlan] NVARCHAR(200) NULL,
    [ExchangeRate] DECIMAL(10,6) NULL,
    [OriginalAmount] DECIMAL(18,2) NULL,
    [OriginalCurrency] NVARCHAR(3) NULL,
    [ReconciliationStatus] INT NOT NULL DEFAULT 1,
    [ReconciliationDate] DATE NULL,
    [BankStatementReference] NVARCHAR(100) NULL,
    [ReceiptNumber] NVARCHAR(50) NULL,
    [ReceiptUrl] NVARCHAR(500) NULL,
    [InvoiceNumber] NVARCHAR(50) NULL,
    [InvoiceUrl] NVARCHAR(500) NULL,
    [TaxInvoiceRequired] BIT NOT NULL DEFAULT 0,
    [TaxInvoiceGenerated] BIT NOT NULL DEFAULT 0,
    [TaxInvoiceNumber] NVARCHAR(50) NULL,
    [VATAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [VATRate] DECIMAL(5,2) NOT NULL DEFAULT 0,
    [TaxExempt] BIT NOT NULL DEFAULT 0,
    [TaxExemptionReason] NVARCHAR(200) NULL,
    [PaymentTerms] NVARCHAR(500) NULL,
    [CreditTerms] NVARCHAR(500) NULL,
    [IsCredit] BIT NOT NULL DEFAULT 0,
    [CreditLimit] DECIMAL(18,2) NULL,
    [CreditUsed] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [CreditAvailable] DECIMAL(18,2) NULL,
    [ComplianceFlags] NVARCHAR(500) NULL,
    [RiskScore] INT NULL,
    [FraudFlags] NVARCHAR(500) NULL,
    [VerificationStatus] INT NOT NULL DEFAULT 1,
    [VerificationDate] DATETIME2 NULL,
    [VerifiedBy] UNIQUEIDENTIFIER NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_EventPayment_Event] FOREIGN KEY ([EventId]) REFERENCES [Events].[Event]([Id]),
    CONSTRAINT [FK_EventPayment_ProcessedBy] FOREIGN KEY ([ProcessedBy]) REFERENCES [Core].[Staff]([Id]),
    CONSTRAINT [FK_EventPayment_ApprovedBy] FOREIGN KEY ([ApprovedBy]) REFERENCES [Core].[Staff]([Id]),
    CONSTRAINT [CK_EventPayment_PaymentType] CHECK ([PaymentType] IN (1, 2, 3, 4, 5)), -- Deposit, FullPayment, PartialPayment, Refund, InstallmentPayment
    CONSTRAINT [CK_EventPayment_PaymentMethod] CHECK ([PaymentMethod] IN (1, 2, 3, 4, 5, 6, 7, 8)), -- Cash, CreditCard, DebitCard, BankTransfer, DigitalWallet, Check, Credit, Other
    CONSTRAINT [CK_EventPayment_PaymentStatus] CHECK ([PaymentStatus] IN (1, 2, 3, 4, 5, 6, 7)), -- Pending, Completed, Failed, Cancelled, Refunded, PartiallyRefunded, Disputed
    CONSTRAINT [CK_EventPayment_DisputeStatus] CHECK ([DisputeStatus] IN (0, 1, 2, 3, 4)), -- None, Open, UnderReview, Resolved, Lost
    CONSTRAINT [CK_EventPayment_ReconciliationStatus] CHECK ([ReconciliationStatus] IN (1, 2, 3, 4)), -- Pending, Reconciled, Discrepancy, Investigating
    CONSTRAINT [CK_EventPayment_VerificationStatus] CHECK ([VerificationStatus] IN (1, 2, 3, 4)), -- Pending, Verified, Failed, NotRequired
    CONSTRAINT [CK_EventPayment_Amount] CHECK ([Amount] > 0),
    CONSTRAINT [CK_EventPayment_TaxAmount] CHECK ([TaxAmount] >= 0),
    CONSTRAINT [CK_EventPayment_FeeAmount] CHECK ([FeeAmount] >= 0),
    CONSTRAINT [CK_EventPayment_NetAmount] CHECK ([NetAmount] >= 0),
    CONSTRAINT [CK_EventPayment_DiscountAmount] CHECK ([DiscountAmount] >= 0),
    CONSTRAINT [CK_EventPayment_DiscountPercentage] CHECK ([DiscountPercentage] >= 0 AND [DiscountPercentage] <= 100),
    CONSTRAINT [CK_EventPayment_RefundAmount] CHECK ([RefundAmount] >= 0 AND [RefundAmount] <= [Amount]),
    CONSTRAINT [CK_EventPayment_ChargebackAmount] CHECK ([ChargebackAmount] >= 0),
    CONSTRAINT [CK_EventPayment_RetryCount] CHECK ([RetryCount] >= 0),
    CONSTRAINT [CK_EventPayment_InstallmentNumber] CHECK ([InstallmentNumber] IS NULL OR [InstallmentNumber] > 0),
    CONSTRAINT [CK_EventPayment_TotalInstallments] CHECK ([TotalInstallments] IS NULL OR [TotalInstallments] > 0),
    CONSTRAINT [CK_EventPayment_ExchangeRate] CHECK ([ExchangeRate] IS NULL OR [ExchangeRate] > 0),
    CONSTRAINT [CK_EventPayment_OriginalAmount] CHECK ([OriginalAmount] IS NULL OR [OriginalAmount] > 0),
    CONSTRAINT [CK_EventPayment_VATAmount] CHECK ([VATAmount] >= 0),
    CONSTRAINT [CK_EventPayment_VATRate] CHECK ([VATRate] >= 0 AND [VATRate] <= 100),
    CONSTRAINT [CK_EventPayment_CreditLimit] CHECK ([CreditLimit] IS NULL OR [CreditLimit] >= 0),
    CONSTRAINT [CK_EventPayment_CreditUsed] CHECK ([CreditUsed] >= 0),
    CONSTRAINT [CK_EventPayment_CreditAvailable] CHECK ([CreditAvailable] IS NULL OR [CreditAvailable] >= 0),
    CONSTRAINT [CK_EventPayment_RiskScore] CHECK ([RiskScore] IS NULL OR ([RiskScore] >= 0 AND [RiskScore] <= 100)),
    CONSTRAINT [CK_EventPayment_IsPartialRefund] CHECK ([IsPartialRefund] IN (0, 1)),
    CONSTRAINT [CK_EventPayment_IsRecurring] CHECK ([IsRecurring] IN (0, 1)),
    CONSTRAINT [CK_EventPayment_TaxInvoiceRequired] CHECK ([TaxInvoiceRequired] IN (0, 1)),
    CONSTRAINT [CK_EventPayment_TaxInvoiceGenerated] CHECK ([TaxInvoiceGenerated] IN (0, 1)),
    CONSTRAINT [CK_EventPayment_TaxExempt] CHECK ([TaxExempt] IN (0, 1)),
    CONSTRAINT [CK_EventPayment_IsCredit] CHECK ([IsCredit] IN (0, 1)),
    CONSTRAINT [CK_EventPayment_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for EventPayment table
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_EventId] ON [Events].[EventPayment] ([EventId]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_PaymentType] ON [Events].[EventPayment] ([PaymentType]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_PaymentMethod] ON [Events].[EventPayment] ([PaymentMethod]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_PaymentStatus] ON [Events].[EventPayment] ([PaymentStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_PaymentDate] ON [Events].[EventPayment] ([PaymentDate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_DueDate] ON [Events].[EventPayment] ([DueDate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_ProcessedDate] ON [Events].[EventPayment] ([ProcessedDate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_TransactionId] ON [Events].[EventPayment] ([TransactionId]) WHERE [TransactionId] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_PaymentReference] ON [Events].[EventPayment] ([PaymentReference]) WHERE [PaymentReference] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_GatewayTransactionId] ON [Events].[EventPayment] ([GatewayTransactionId]) WHERE [GatewayTransactionId] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_PaymentGateway] ON [Events].[EventPayment] ([PaymentGateway]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_ProcessedBy] ON [Events].[EventPayment] ([ProcessedBy]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_ApprovedBy] ON [Events].[EventPayment] ([ApprovedBy]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_RefundDate] ON [Events].[EventPayment] ([RefundDate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_ChargebackDate] ON [Events].[EventPayment] ([ChargebackDate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_DisputeStatus] ON [Events].[EventPayment] ([DisputeStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_ReconciliationStatus] ON [Events].[EventPayment] ([ReconciliationStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_VerificationStatus] ON [Events].[EventPayment] ([VerificationStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_IsRecurring] ON [Events].[EventPayment] ([IsRecurring]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_NextPaymentDate] ON [Events].[EventPayment] ([NextPaymentDate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_ReceiptNumber] ON [Events].[EventPayment] ([ReceiptNumber]) WHERE [ReceiptNumber] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_InvoiceNumber] ON [Events].[EventPayment] ([InvoiceNumber]) WHERE [InvoiceNumber] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_TaxInvoiceNumber] ON [Events].[EventPayment] ([TaxInvoiceNumber]) WHERE [TaxInvoiceNumber] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_EventId_PaymentStatus] ON [Events].[EventPayment] ([EventId], [PaymentStatus]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_PaymentDate_PaymentStatus] ON [Events].[EventPayment] ([PaymentDate], [PaymentStatus]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_PaymentStatus_DueDate] ON [Events].[EventPayment] ([PaymentStatus], [DueDate]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_EventPayment_ProcessedBy_PaymentDate] ON [Events].[EventPayment] ([ProcessedBy], [PaymentDate]) WHERE [IsDeleted] = 0;
GO

