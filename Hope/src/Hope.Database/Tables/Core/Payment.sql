-- Payment table - Payment transactions for reservations and services
CREATE TABLE [Core].[Payment] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [ReservationId] UNIQUEIDENTIFIER NOT NULL,
    [PaymentType] INT NOT NULL,
    [PaymentMethod] INT NOT NULL,
    [Amount] DECIMAL(18,2) NOT NULL,
    [Currency] NVARCHAR(3) NOT NULL DEFAULT 'USD',
    [Status] INT NOT NULL DEFAULT 1,
    [TransactionId] NVARCHAR(100) NULL,
    [PaymentReference] NVARCHAR(255) NULL,
    [AuthorizationCode] NVARCHAR(50) NULL,
    [PaymentDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [ProcessedDate] DATETIME2 NULL,
    [RefundedDate] DATETIME2 NULL,
    [RefundAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [CardLast4Digits] NVARCHAR(4) NULL,
    [CardType] NVARCHAR(50) NULL,
    [PaymentGateway] NVARCHAR(50) NULL,
    [GatewayTransactionId] NVARCHAR(100) NULL,
    [GatewayResponse] NVARCHAR(MAX) NULL,
    [FailureReason] NVARCHAR(500) NULL,
    [Notes] NVARCHAR(1000) NULL,
    [ProcessedBy] UNIQUEIDENTIFIER NULL,
    [RefundedBy] UNIQUEIDENTIFIER NULL,
    [TaxAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [FeeAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [NetAmount] DECIMAL(18,2) NOT NULL,
    [ExchangeRate] DECIMAL(10,6) NULL,
    [OriginalAmount] DECIMAL(18,2) NULL,
    [OriginalCurrency] NVARCHAR(3) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_Payment_Reservation] FOREIGN KEY ([ReservationId]) REFERENCES [Core].[Reservation]([Id]),
    CONSTRAINT [CK_Payment_PaymentType] CHECK ([PaymentType] IN (1, 2, 3, 4)), -- Deposit, FullPayment, PartialPayment, Refund
    CONSTRAINT [CK_Payment_PaymentMethod] CHECK ([PaymentMethod] IN (1, 2, 3, 4, 5, 6, 7)), -- Cash, CreditCard, DebitCard, BankTransfer, DigitalWallet, Check, Other
    CONSTRAINT [CK_Payment_Status] CHECK ([Status] IN (1, 2, 3, 4, 5)), -- Pending, Completed, Failed, Cancelled, Refunded
    CONSTRAINT [CK_Payment_Amount] CHECK ([Amount] > 0),
    CONSTRAINT [CK_Payment_RefundAmount] CHECK ([RefundAmount] >= 0 AND [RefundAmount] <= [Amount]),
    CONSTRAINT [CK_Payment_TaxAmount] CHECK ([TaxAmount] >= 0),
    CONSTRAINT [CK_Payment_FeeAmount] CHECK ([FeeAmount] >= 0),
    CONSTRAINT [CK_Payment_NetAmount] CHECK ([NetAmount] >= 0),
    CONSTRAINT [CK_Payment_ExchangeRate] CHECK ([ExchangeRate] IS NULL OR [ExchangeRate] > 0),
    CONSTRAINT [CK_Payment_OriginalAmount] CHECK ([OriginalAmount] IS NULL OR [OriginalAmount] > 0),
    CONSTRAINT [CK_Payment_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for Payment table
GO
CREATE NONCLUSTERED INDEX [IX_Payment_ReservationId] ON [Core].[Payment] ([ReservationId]);
GO
CREATE NONCLUSTERED INDEX [IX_Payment_PaymentType] ON [Core].[Payment] ([PaymentType]);
GO
CREATE NONCLUSTERED INDEX [IX_Payment_PaymentMethod] ON [Core].[Payment] ([PaymentMethod]);
GO
CREATE NONCLUSTERED INDEX [IX_Payment_Status] ON [Core].[Payment] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_Payment_PaymentDate] ON [Core].[Payment] ([PaymentDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Payment_ProcessedDate] ON [Core].[Payment] ([ProcessedDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Payment_TransactionId] ON [Core].[Payment] ([TransactionId]) WHERE [TransactionId] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_Payment_PaymentReference] ON [Core].[Payment] ([PaymentReference]) WHERE [PaymentReference] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_Payment_GatewayTransactionId] ON [Core].[Payment] ([GatewayTransactionId]) WHERE [GatewayTransactionId] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_Payment_PaymentGateway] ON [Core].[Payment] ([PaymentGateway]);
GO
CREATE NONCLUSTERED INDEX [IX_Payment_ProcessedBy] ON [Core].[Payment] ([ProcessedBy]);
GO
CREATE NONCLUSTERED INDEX [IX_Payment_ReservationId_Status] ON [Core].[Payment] ([ReservationId], [Status]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Payment_PaymentDate_Status] ON [Core].[Payment] ([PaymentDate], [Status]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Payment_Status_PaymentDate] ON [Core].[Payment] ([Status], [PaymentDate]) WHERE [IsDeleted] = 0;
GO

