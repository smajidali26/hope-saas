-- InventoryItem table - Hotel inventory tracking and management
CREATE TABLE [Analytics].[InventoryItem] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [DepartmentId] UNIQUEIDENTIFIER NULL,
    [ItemCode] NVARCHAR(50) NOT NULL,
    [ItemName] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [Category] NVARCHAR(100) NOT NULL,
    [SubCategory] NVARCHAR(100) NULL,
    [Brand] NVARCHAR(100) NULL,
    [Model] NVARCHAR(100) NULL,
    [SerialNumber] NVARCHAR(100) NULL,
    [UnitOfMeasure] NVARCHAR(20) NOT NULL,
    [CurrentStock] DECIMAL(18,4) NOT NULL DEFAULT 0,
    [MinimumStock] DECIMAL(18,4) NOT NULL DEFAULT 0,
    [MaximumStock] DECIMAL(18,4) NOT NULL DEFAULT 0,
    [ReorderPoint] DECIMAL(18,4) NOT NULL DEFAULT 0,
    [ReorderQuantity] DECIMAL(18,4) NOT NULL DEFAULT 0,
    [UnitCost] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [TotalValue] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [AverageCost] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [LastPurchasePrice] DECIMAL(18,2) NULL,
    [LastPurchaseDate] DATE NULL,
    [Supplier] NVARCHAR(200) NULL,
    [SupplierCode] NVARCHAR(50) NULL,
    [LeadTimeDays] INT NULL,
    [ShelfLife] INT NULL,
    [ExpiryTracking] BIT NOT NULL DEFAULT 0,
    [Location] NVARCHAR(200) NULL,
    [StorageConditions] NVARCHAR(200) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [IsConsumable] BIT NOT NULL DEFAULT 1,
    [IsFixed] BIT NOT NULL DEFAULT 0,
    [IsPerishable] BIT NOT NULL DEFAULT 0,
    [RequiresApproval] BIT NOT NULL DEFAULT 0,
    [ApprovalLimit] DECIMAL(18,2) NULL,
    [CriticalItem] BIT NOT NULL DEFAULT 0,
    [ABC_Classification] NVARCHAR(1) NULL,
    [VED_Classification] NVARCHAR(1) NULL,
    [FastMoving] BIT NOT NULL DEFAULT 0,
    [SlowMoving] BIT NOT NULL DEFAULT 0,
    [Usage30Days] DECIMAL(18,4) NOT NULL DEFAULT 0,
    [Usage90Days] DECIMAL(18,4) NOT NULL DEFAULT 0,
    [Usage365Days] DECIMAL(18,4) NOT NULL DEFAULT 0,
    [AverageUsagePerDay] DECIMAL(18,4) NOT NULL DEFAULT 0,
    [TurnoverRate] DECIMAL(8,4) NOT NULL DEFAULT 0,
    [StockoutDays] INT NOT NULL DEFAULT 0,
    [OverstockDays] INT NOT NULL DEFAULT 0,
    [CarryingCostPercentage] DECIMAL(5,2) NOT NULL DEFAULT 0,
    [AnnualCarryingCost] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [OrderingCost] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [StockoutCost] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [EOQ] DECIMAL(18,4) NULL,
    [SafetyStock] DECIMAL(18,4) NULL,
    [ServiceLevel] DECIMAL(5,2) NULL,
    [DemandVariability] DECIMAL(8,4) NULL,
    [SeasonalPattern] NVARCHAR(200) NULL,
    [ForecastAccuracy] DECIMAL(5,2) NULL,
    [LastCountDate] DATE NULL,
    [LastCountQuantity] DECIMAL(18,4) NULL,
    [CountVariance] DECIMAL(18,4) NULL,
    [CycleCountFrequency] NVARCHAR(20) NULL,
    [NextCountDate] DATE NULL,
    [BarCode] NVARCHAR(100) NULL,
    [QRCode] NVARCHAR(100) NULL,
    [RFID] NVARCHAR(100) NULL,
    [Images] NVARCHAR(MAX) NULL,
    [Documentation] NVARCHAR(MAX) NULL,
    [WarrantyInformation] NVARCHAR(500) NULL,
    [MaintenanceSchedule] NVARCHAR(500) NULL,
    [ComplianceRequirements] NVARCHAR(500) NULL,
    [EnvironmentalImpact] NVARCHAR(200) NULL,
    [Recyclable] BIT NOT NULL DEFAULT 0,
    [HazardousMaterial] BIT NOT NULL DEFAULT 0,
    [SpecialHandling] NVARCHAR(500) NULL,
    [QualityStandards] NVARCHAR(500) NULL,
    [CertificationRequired] BIT NOT NULL DEFAULT 0,
    [CertificationDetails] NVARCHAR(500) NULL,
    [Tags] NVARCHAR(500) NULL,
    [Notes] NVARCHAR(1000) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_InventoryItem_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [FK_InventoryItem_Department] FOREIGN KEY ([DepartmentId]) REFERENCES [Core].[Department]([Id]),
    CONSTRAINT [CK_InventoryItem_ABC_Classification] CHECK ([ABC_Classification] IS NULL OR [ABC_Classification] IN ('A', 'B', 'C')),
    CONSTRAINT [CK_InventoryItem_VED_Classification] CHECK ([VED_Classification] IS NULL OR [VED_Classification] IN ('V', 'E', 'D')),
    CONSTRAINT [CK_InventoryItem_CycleCountFrequency] CHECK ([CycleCountFrequency] IS NULL OR [CycleCountFrequency] IN ('Daily', 'Weekly', 'Monthly', 'Quarterly', 'Yearly')),
    CONSTRAINT [CK_InventoryItem_CurrentStock] CHECK ([CurrentStock] >= 0),
    CONSTRAINT [CK_InventoryItem_MinimumStock] CHECK ([MinimumStock] >= 0),
    CONSTRAINT [CK_InventoryItem_MaximumStock] CHECK ([MaximumStock] >= [MinimumStock]),
    CONSTRAINT [CK_InventoryItem_ReorderPoint] CHECK ([ReorderPoint] >= 0),
    CONSTRAINT [CK_InventoryItem_ReorderQuantity] CHECK ([ReorderQuantity] >= 0),
    CONSTRAINT [CK_InventoryItem_UnitCost] CHECK ([UnitCost] >= 0),
    CONSTRAINT [CK_InventoryItem_TotalValue] CHECK ([TotalValue] >= 0),
    CONSTRAINT [CK_InventoryItem_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_InventoryItem_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Create unique constraint separately to avoid WHERE clause syntax issues
CREATE UNIQUE NONCLUSTERED INDEX [UQ_InventoryItem_Hotel_ItemCode] ON [Analytics].[InventoryItem] ([HotelId], [ItemCode]) WHERE [IsDeleted] = 0;
GO

-- Indexes for InventoryItem table
CREATE NONCLUSTERED INDEX [IX_InventoryItem_HotelId] ON [Analytics].[InventoryItem] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_InventoryItem_DepartmentId] ON [Analytics].[InventoryItem] ([DepartmentId]);
GO
CREATE NONCLUSTERED INDEX [IX_InventoryItem_Category] ON [Analytics].[InventoryItem] ([Category]);
GO
CREATE NONCLUSTERED INDEX [IX_InventoryItem_IsActive] ON [Analytics].[InventoryItem] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_InventoryItem_CriticalItem] ON [Analytics].[InventoryItem] ([CriticalItem]);
GO
CREATE NONCLUSTERED INDEX [IX_InventoryItem_ABC_Classification] ON [Analytics].[InventoryItem] ([ABC_Classification]);
GO
CREATE NONCLUSTERED INDEX [IX_InventoryItem_BarCode] ON [Analytics].[InventoryItem] ([BarCode]) WHERE [BarCode] IS NOT NULL;
GO
