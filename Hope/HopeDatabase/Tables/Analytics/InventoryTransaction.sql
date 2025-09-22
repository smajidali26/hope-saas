-- InventoryTransaction table - Inventory movement and transaction tracking
CREATE TABLE [Analytics].[InventoryTransaction] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [InventoryItemId] UNIQUEIDENTIFIER NOT NULL,
    [TransactionNumber] NVARCHAR(50) NOT NULL,
    [TransactionType] NVARCHAR(50) NOT NULL,
    [TransactionDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [Quantity] DECIMAL(18,4) NOT NULL,
    [UnitCost] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [TotalCost] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [BalanceAfterTransaction] DECIMAL(18,4) NOT NULL,
    [ReasonCode] NVARCHAR(50) NOT NULL,
    [ReasonDescription] NVARCHAR(500) NULL,
    [ReferenceNumber] NVARCHAR(100) NULL,
    [ReferenceType] NVARCHAR(50) NULL,
    [SourceLocation] NVARCHAR(200) NULL,
    [DestinationLocation] NVARCHAR(200) NULL,
    [Supplier] NVARCHAR(200) NULL,
    [SupplierInvoiceNumber] NVARCHAR(100) NULL,
    [PurchaseOrderNumber] NVARCHAR(100) NULL,
    [ReceiptNumber] NVARCHAR(100) NULL,
    [RequestedBy] UNIQUEIDENTIFIER NULL,
    [ApprovedBy] UNIQUEIDENTIFIER NULL,
    [ProcessedBy] UNIQUEIDENTIFIER NOT NULL,
    [DepartmentId] UNIQUEIDENTIFIER NULL,
    [CostCenter] NVARCHAR(50) NULL,
    [Project] NVARCHAR(100) NULL,
    [BatchNumber] NVARCHAR(100) NULL,
    [LotNumber] NVARCHAR(100) NULL,
    [ExpiryDate] DATE NULL,
    [ManufacturingDate] DATE NULL,
    [SerialNumbers] NVARCHAR(1000) NULL,
    [QualityCheckRequired] BIT NOT NULL DEFAULT 0,
    [QualityCheckCompleted] BIT NOT NULL DEFAULT 0,
    [QualityCheckResult] NVARCHAR(50) NULL,
    [QualityCheckDate] DATETIME2 NULL,
    [QualityCheckBy] UNIQUEIDENTIFIER NULL,
    [DefectiveQuantity] DECIMAL(18,4) NULL,
    [AcceptedQuantity] DECIMAL(18,4) NULL,
    [RejectedQuantity] DECIMAL(18,4) NULL,
    [ReturnedQuantity] DECIMAL(18,4) NULL,
    [WasteQuantity] DECIMAL(18,4) NULL,
    [SpoilageQuantity] DECIMAL(18,4) NULL,
    [DamageQuantity] DECIMAL(18,4) NULL,
    [AdjustmentReason] NVARCHAR(200) NULL,
    [AdjustmentJustification] NVARCHAR(1000) NULL,
    [AdjustmentApprovedBy] UNIQUEIDENTIFIER NULL,
    [AuditTrail] NVARCHAR(MAX) NULL,
    [SystemGenerated] BIT NOT NULL DEFAULT 0,
    [AutoApproved] BIT NOT NULL DEFAULT 0,
    [RequiresApproval] BIT NOT NULL DEFAULT 0,
    [ApprovalStatus] NVARCHAR(50) NOT NULL DEFAULT 'Approved',
    [ApprovalDate] DATETIME2 NULL,
    [RejectionReason] NVARCHAR(500) NULL,
    [WorkflowStatus] NVARCHAR(50) NOT NULL DEFAULT 'Completed',
    [EstimatedCost] DECIMAL(18,2) NULL,
    [ActualCost] DECIMAL(18,2) NULL,
    [CostVariance] DECIMAL(18,2) NULL,
    [BudgetCode] NVARCHAR(50) NULL,
    [TaxAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [TaxRate] DECIMAL(5,2) NOT NULL DEFAULT 0,
    [DiscountAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [DiscountPercentage] DECIMAL(5,2) NOT NULL DEFAULT 0,
    [FreightCost] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [HandlingCost] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [InsuranceCost] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [OtherCharges] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [NetAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [PaymentTerms] NVARCHAR(100) NULL,
    [PaymentDueDate] DATE NULL,
    [PaymentStatus] NVARCHAR(50) NULL,
    [PaymentReference] NVARCHAR(100) NULL,
    [Currency] NVARCHAR(3) NOT NULL DEFAULT 'USD',
    [ExchangeRate] DECIMAL(10,6) NULL,
    [BaseCurrencyAmount] DECIMAL(18,2) NULL,
    [DocumentPath] NVARCHAR(500) NULL,
    [AttachmentCount] INT NOT NULL DEFAULT 0,
    [Comments] NVARCHAR(1000) NULL,
    [InternalNotes] NVARCHAR(1000) NULL,
    [CustomerVisible] BIT NOT NULL DEFAULT 0,
    [SupplierVisible] BIT NOT NULL DEFAULT 0,
    [IsReconciled] BIT NOT NULL DEFAULT 0,
    [ReconciliationDate] DATE NULL,
    [ReconciliationBy] UNIQUEIDENTIFIER NULL,
    [ReconciliationNotes] NVARCHAR(500) NULL,
    [IsReversed] BIT NOT NULL DEFAULT 0,
    [ReversalTransactionId] UNIQUEIDENTIFIER NULL,
    [ReversalReason] NVARCHAR(500) NULL,
    [ReversalDate] DATETIME2 NULL,
    [ReversalBy] UNIQUEIDENTIFIER NULL,
    [IsLocked] BIT NOT NULL DEFAULT 0,
    [LockReason] NVARCHAR(200) NULL,
    [LockedDate] DATETIME2 NULL,
    [LockedBy] UNIQUEIDENTIFIER NULL,
    [Tags] NVARCHAR(500) NULL,
    [CustomFields] NVARCHAR(MAX) NULL,
    [IntegrationStatus] NVARCHAR(50) NULL,
    [IntegrationReference] NVARCHAR(100) NULL,
    [LastSyncDate] DATETIME2 NULL,
    [SyncErrors] NVARCHAR(1000) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_InventoryTransaction_InventoryItem] FOREIGN KEY ([InventoryItemId]) REFERENCES [Analytics].[InventoryItem]([Id]),
    CONSTRAINT [FK_InventoryTransaction_ProcessedBy] FOREIGN KEY ([ProcessedBy]) REFERENCES [Core].[Staff]([Id]),
    CONSTRAINT [FK_InventoryTransaction_RequestedBy] FOREIGN KEY ([RequestedBy]) REFERENCES [Core].[Staff]([Id]),
    CONSTRAINT [FK_InventoryTransaction_ApprovedBy] FOREIGN KEY ([ApprovedBy]) REFERENCES [Core].[Staff]([Id]),
    CONSTRAINT [FK_InventoryTransaction_Department] FOREIGN KEY ([DepartmentId]) REFERENCES [Core].[Department]([Id]),
    CONSTRAINT [FK_InventoryTransaction_ReversalTransaction] FOREIGN KEY ([ReversalTransactionId]) REFERENCES [Analytics].[InventoryTransaction]([Id]),
    CONSTRAINT [CK_InventoryTransaction_TransactionType] CHECK ([TransactionType] IN ('Purchase', 'Sale', 'Transfer', 'Adjustment', 'Return', 'Consumption', 'Production', 'Disposal', 'Loss', 'Found')),
    CONSTRAINT [CK_InventoryTransaction_ReasonCode] CHECK ([ReasonCode] IN ('Purchase', 'Sale', 'Transfer', 'Adjustment', 'Return', 'Consumption', 'Waste', 'Damage', 'Expiry', 'Theft', 'Loss', 'Found', 'Correction', 'Other')),
    CONSTRAINT [CK_InventoryTransaction_ReferenceType] CHECK ([ReferenceType] IS NULL OR [ReferenceType] IN ('PO', 'SO', 'Invoice', 'Receipt', 'Transfer', 'Adjustment', 'Return', 'Other')),
    CONSTRAINT [CK_InventoryTransaction_QualityCheckResult] CHECK ([QualityCheckResult] IS NULL OR [QualityCheckResult] IN ('Passed', 'Failed', 'Partial', 'Pending')),
    CONSTRAINT [CK_InventoryTransaction_ApprovalStatus] CHECK ([ApprovalStatus] IN ('Pending', 'Approved', 'Rejected', 'Cancelled')),
    CONSTRAINT [CK_InventoryTransaction_WorkflowStatus] CHECK ([WorkflowStatus] IN ('Pending', 'InProgress', 'Completed', 'Cancelled', 'OnHold')),
    CONSTRAINT [CK_InventoryTransaction_PaymentStatus] CHECK ([PaymentStatus] IS NULL OR [PaymentStatus] IN ('Pending', 'Partial', 'Paid', 'Overdue', 'Cancelled')),
    CONSTRAINT [CK_InventoryTransaction_IntegrationStatus] CHECK ([IntegrationStatus] IS NULL OR [IntegrationStatus] IN ('Pending', 'Synced', 'Failed', 'Ignored')),
    CONSTRAINT [CK_InventoryTransaction_Quantity] CHECK ([Quantity] != 0),
    CONSTRAINT [CK_InventoryTransaction_UnitCost] CHECK ([UnitCost] >= 0),
    CONSTRAINT [CK_InventoryTransaction_TotalCost] CHECK ([TotalCost] >= 0),
    CONSTRAINT [CK_InventoryTransaction_BalanceAfterTransaction] CHECK ([BalanceAfterTransaction] >= 0),
    CONSTRAINT [CK_InventoryTransaction_IsDeleted] CHECK ([IsDeleted] IN (0, 1)),
    );
GO

-- Indexes for InventoryTransaction table
CREATE UNIQUE NONCLUSTERED INDEX [IX_InventoryTransaction_TransactionNumber] ON [Analytics].[InventoryTransaction] ([TransactionNumber]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_InventoryTransaction_InventoryItemId] ON [Analytics].[InventoryTransaction] ([InventoryItemId]);
GO
CREATE NONCLUSTERED INDEX [IX_InventoryTransaction_TransactionType] ON [Analytics].[InventoryTransaction] ([TransactionType]);
GO
CREATE NONCLUSTERED INDEX [IX_InventoryTransaction_TransactionDate] ON [Analytics].[InventoryTransaction] ([TransactionDate]);
GO
CREATE NONCLUSTERED INDEX [IX_InventoryTransaction_ProcessedBy] ON [Analytics].[InventoryTransaction] ([ProcessedBy]);
GO
CREATE NONCLUSTERED INDEX [IX_InventoryTransaction_DepartmentId] ON [Analytics].[InventoryTransaction] ([DepartmentId]);
GO
CREATE NONCLUSTERED INDEX [IX_InventoryTransaction_ApprovalStatus] ON [Analytics].[InventoryTransaction] ([ApprovalStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_InventoryTransaction_WorkflowStatus] ON [Analytics].[InventoryTransaction] ([WorkflowStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_InventoryTransaction_InventoryItemId_TransactionDate] ON [Analytics].[InventoryTransaction] ([InventoryItemId], [TransactionDate]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_InventoryTransaction_TransactionType_TransactionDate] ON [Analytics].[InventoryTransaction] ([TransactionType], [TransactionDate]) WHERE [IsDeleted] = 0;
GO

