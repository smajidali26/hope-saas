using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hope.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingSubscriptionAndInvoiceColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Analytics");

            migrationBuilder.EnsureSchema(
                name: "Core");

            migrationBuilder.EnsureSchema(
                name: "Events");

            migrationBuilder.EnsureSchema(
                name: "SaaS");

            migrationBuilder.CreateTable(
                name: "Guest",
                schema: "Core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "date", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Nationality = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PassportNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IdentificationNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IdentificationType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    State = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EmergencyContactName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EmergencyContactPhone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LoyaltyLevel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Standard"),
                    LoyaltyPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    TotalStays = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    TotalSpent = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    LastStayDate = table.Column<DateTime>(type: "date", nullable: true),
                    PreferredLanguage = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "en-US"),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsVIP = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsBlacklisted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    BlacklistReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MarketingConsent = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CommunicationPreferences = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsVip = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guest", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permission",
                schema: "SaaS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permission", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Role",
                schema: "SaaS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsSystemRole = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Role", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoomType",
                schema: "Core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    BasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Size = table.Column<int>(type: "int", nullable: false),
                    Amenities = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SubscriptionPlan",
                schema: "SaaS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BillingPeriod = table.Column<int>(type: "int", nullable: false),
                    MaxHotels = table.Column<int>(type: "int", nullable: false),
                    MaxUsers = table.Column<int>(type: "int", nullable: false),
                    MaxRooms = table.Column<int>(type: "int", nullable: false),
                    HasAdvancedAnalytics = table.Column<bool>(type: "bit", nullable: false),
                    HasAIFeatures = table.Column<bool>(type: "bit", nullable: false),
                    HasEventManagement = table.Column<bool>(type: "bit", nullable: false),
                    HasInventoryManagement = table.Column<bool>(type: "bit", nullable: false),
                    HasMultiLanguageSupport = table.Column<bool>(type: "bit", nullable: false),
                    HasApiAccess = table.Column<bool>(type: "bit", nullable: false),
                    HasCustomBranding = table.Column<bool>(type: "bit", nullable: false),
                    HasPrioritySupport = table.Column<bool>(type: "bit", nullable: false),
                    Features = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Limitations = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsPublic = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionPlan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GuestAnalytic",
                schema: "Analytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TotalStays = table.Column<int>(type: "int", nullable: false),
                    TotalSpent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AverageStayDuration = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    PreferredRoomType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PreferredServices = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SatisfactionScore = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    BehaviorPattern = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastAnalyzed = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuestAnalytic", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GuestAnalytic_Guest_GuestId",
                        column: x => x.GuestId,
                        principalSchema: "Core",
                        principalTable: "Guest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GuestPreference",
                schema: "Core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreferenceType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreferenceValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuestPreference", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GuestPreference_Guest_GuestId",
                        column: x => x.GuestId,
                        principalSchema: "Core",
                        principalTable: "Guest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RolePermission",
                schema: "SaaS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermissionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolePermission_Permission_PermissionId",
                        column: x => x.PermissionId,
                        principalSchema: "SaaS",
                        principalTable: "Permission",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermission_Role_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "SaaS",
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PricingRecommendation",
                schema: "Analytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoomTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RecommendedPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CurrentPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PriceChangePercentage = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    Reasoning = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ExpectedRevenueLift = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsApplied = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PricingRecommendation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PricingRecommendation_RoomType_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalSchema: "Core",
                        principalTable: "RoomType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DemandPrediction",
                schema: "Analytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PredictionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TargetDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PredictedOccupancy = table.Column<int>(type: "int", nullable: false),
                    PredictedRevenue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Confidence = table.Column<decimal>(type: "decimal(5,4)", nullable: false),
                    Factors = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DemandPrediction", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Department",
                schema: "Core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ManagerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Department", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Event",
                schema: "Events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    HotelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventSpaceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpectedAttendees = table.Column<int>(type: "int", nullable: false),
                    ActualAttendees = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ServiceCharges = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SpecialRequirements = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    CateringRequirements = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    TechnicalRequirements = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ContactPersonName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContactPersonEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ContactPersonPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SetupStartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TeardownEndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InternalNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ContractTerms = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: false),
                    RequiresSecurityClearance = table.Column<bool>(type: "bit", nullable: false),
                    CancellationReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancelledByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Event", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Event_Guest_OrganizerId",
                        column: x => x.OrganizerId,
                        principalSchema: "Core",
                        principalTable: "Guest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EventAttendee",
                schema: "Events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Company = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Position = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    InvitedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ConfirmedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckInTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckOutTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DietaryRestrictions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SpecialNeeds = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    BadgeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BadgeTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RequiresAccommodation = table.Column<bool>(type: "bit", nullable: false),
                    AccommodationRequests = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsVip = table.Column<bool>(type: "bit", nullable: false),
                    IsKeynoteSpeaker = table.Column<bool>(type: "bit", nullable: false),
                    IsSpeaker = table.Column<bool>(type: "bit", nullable: false),
                    IsPanelist = table.Column<bool>(type: "bit", nullable: false),
                    SessionsAttending = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    RegistrationSource = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RegistrationFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RegistrationFeePaid = table.Column<bool>(type: "bit", nullable: false),
                    RegistrationFeePaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaymentReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    QrCode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TableNumber = table.Column<int>(type: "int", nullable: true),
                    SeatNumber = table.Column<int>(type: "int", nullable: true),
                    EmergencyContactName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EmergencyContactPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HasSignedWaiver = table.Column<bool>(type: "bit", nullable: false),
                    WaiverSignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CustomFields = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventAttendee", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventAttendee_Event_EventId",
                        column: x => x.EventId,
                        principalSchema: "Events",
                        principalTable: "Event",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventPayment",
                schema: "Events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsRefund = table.Column<bool>(type: "bit", nullable: false),
                    RefundForPaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ProcessedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventPayment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventPayment_EventPayment_RefundForPaymentId",
                        column: x => x.RefundForPaymentId,
                        principalSchema: "Events",
                        principalTable: "EventPayment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EventPayment_Event_EventId",
                        column: x => x.EventId,
                        principalSchema: "Events",
                        principalTable: "Event",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventService",
                schema: "Events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServiceName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProviderName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProviderContact = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ServiceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ServiceStartTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    ServiceEndTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Requirements = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsExternalProvider = table.Column<bool>(type: "bit", nullable: false),
                    RequiresSetup = table.Column<bool>(type: "bit", nullable: false),
                    SetupDuration = table.Column<TimeSpan>(type: "time", nullable: true),
                    RequiresTeardown = table.Column<bool>(type: "bit", nullable: false),
                    TeardownDuration = table.Column<TimeSpan>(type: "time", nullable: true),
                    SetupCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TeardownCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    ConfirmedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ConfirmedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CancellationReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaymentReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventService", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventService_Event_EventId",
                        column: x => x.EventId,
                        principalSchema: "Events",
                        principalTable: "Event",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventEquipment",
                schema: "Events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventSpaceEquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    RentalCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DeliveredAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PickedUpAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Condition = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    RequiresSetup = table.Column<bool>(type: "bit", nullable: false),
                    RequiresTechnician = table.Column<bool>(type: "bit", nullable: false),
                    TechnicianNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventEquipment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventEquipment_Event_EventId",
                        column: x => x.EventId,
                        principalSchema: "Events",
                        principalTable: "Event",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventSpace",
                schema: "Events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    MaxCapacity = table.Column<int>(type: "int", nullable: false),
                    ComfortableCapacity = table.Column<int>(type: "int", nullable: false),
                    AreaSquareMeters = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    CeilingHeight = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AvailableEquipment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    HourlyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DailyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WeeklyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CleaningFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SecurityDeposit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsAccessible = table.Column<bool>(type: "bit", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AccessInstructions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    SetupRequirements = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    SafetyInstructions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    HasNaturalLight = table.Column<bool>(type: "bit", nullable: false),
                    HasAirConditioning = table.Column<bool>(type: "bit", nullable: false),
                    HasWifi = table.Column<bool>(type: "bit", nullable: false),
                    HasParkingAccess = table.Column<bool>(type: "bit", nullable: false),
                    IsWheelchairAccessible = table.Column<bool>(type: "bit", nullable: false),
                    AllowsCatering = table.Column<bool>(type: "bit", nullable: false),
                    AllowsAlcohol = table.Column<bool>(type: "bit", nullable: false),
                    LayoutOptions = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Images = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    MinBookingHours = table.Column<int>(type: "int", nullable: false),
                    MaxBookingDays = table.Column<int>(type: "int", nullable: false),
                    AdvanceBookingRequired = table.Column<TimeSpan>(type: "time", nullable: false),
                    CancellationNoticeRequired = table.Column<TimeSpan>(type: "time", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventSpace", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EventSpaceEquipment",
                schema: "Events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventSpaceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    QuantityAvailable = table.Column<int>(type: "int", nullable: false),
                    DailyRentalRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HourlyRentalRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsIncludedInBasePrice = table.Column<bool>(type: "bit", nullable: false),
                    RequiresSetup = table.Column<bool>(type: "bit", nullable: false),
                    RequiresTechnician = table.Column<bool>(type: "bit", nullable: false),
                    SetupInstructions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Specifications = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    MaintenanceNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    LastMaintenanceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextMaintenanceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventSpaceEquipment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventSpaceEquipment_EventSpace_EventSpaceId",
                        column: x => x.EventSpaceId,
                        principalSchema: "Events",
                        principalTable: "EventSpace",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventSpaceUnavailability",
                schema: "Events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventSpaceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventSpaceUnavailability", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventSpaceUnavailability_EventSpace_EventSpaceId",
                        column: x => x.EventSpaceId,
                        principalSchema: "Events",
                        principalTable: "EventSpace",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GuestFeedback",
                schema: "Analytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReservationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OverallRating = table.Column<int>(type: "int", nullable: false),
                    RoomRating = table.Column<int>(type: "int", nullable: false),
                    ServiceRating = table.Column<int>(type: "int", nullable: false),
                    StaffRating = table.Column<int>(type: "int", nullable: false),
                    CleanlinessRating = table.Column<int>(type: "int", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    PositiveAspects = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    NegativeAspects = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Sentiment = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuestFeedback", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hotel",
                schema: "Core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    State = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    Website = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StarRating = table.Column<int>(type: "int", nullable: true),
                    CheckInTime = table.Column<TimeSpan>(type: "time", nullable: false, defaultValue: new TimeSpan(0, 15, 0, 0, 0)),
                    CheckOutTime = table.Column<TimeSpan>(type: "time", nullable: false, defaultValue: new TimeSpan(0, 11, 0, 0, 0)),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false, defaultValue: "USD"),
                    TimeZone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "UTC"),
                    Language = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "en-US"),
                    Amenities = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Policies = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Settings = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hotel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InventoryItem",
                schema: "Analytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SKU = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CurrentStock = table.Column<int>(type: "int", nullable: false),
                    MinimumStock = table.Column<int>(type: "int", nullable: false),
                    MaximumStock = table.Column<int>(type: "int", nullable: false),
                    UnitCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Supplier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LastRestocked = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryItem_Hotel_HotelId",
                        column: x => x.HotelId,
                        principalSchema: "Core",
                        principalTable: "Hotel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OccupancyAnalytic",
                schema: "Analytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalRooms = table.Column<int>(type: "int", nullable: false),
                    OccupiedRooms = table.Column<int>(type: "int", nullable: false),
                    AvailableRooms = table.Column<int>(type: "int", nullable: false),
                    OutOfOrderRooms = table.Column<int>(type: "int", nullable: false),
                    OccupancyRate = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    AverageStayDuration = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OccupancyAnalytic", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OccupancyAnalytic_Hotel_HotelId",
                        column: x => x.HotelId,
                        principalSchema: "Core",
                        principalTable: "Hotel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OperationalMetric",
                schema: "Analytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AverageCheckInTime = table.Column<long>(type: "bigint", nullable: false),
                    AverageCheckOutTime = table.Column<long>(type: "bigint", nullable: false),
                    AverageRoomCleaningTime = table.Column<long>(type: "bigint", nullable: false),
                    MaintenanceRequestsCount = table.Column<int>(type: "int", nullable: false),
                    AverageMaintenanceResponseTime = table.Column<long>(type: "bigint", nullable: false),
                    StaffEfficiencyScore = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    GuestComplaintsCount = table.Column<int>(type: "int", nullable: false),
                    AverageComplaintResolutionTime = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationalMetric", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperationalMetric_Hotel_HotelId",
                        column: x => x.HotelId,
                        principalSchema: "Core",
                        principalTable: "Hotel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RevenueAnalytic",
                schema: "Analytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RoomRevenue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ServiceRevenue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalRevenue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OccupancyRate = table.Column<int>(type: "int", nullable: false),
                    AverageRoomRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RevenuePAR = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RevenueAnalytic", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RevenueAnalytic_Hotel_HotelId",
                        column: x => x.HotelId,
                        principalSchema: "Core",
                        principalTable: "Hotel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Room",
                schema: "Core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoomNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HotelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoomTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Floor = table.Column<int>(type: "int", nullable: true),
                    Building = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastCleanedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastMaintenanceAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextMaintenanceAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Features = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Condition = table.Column<int>(type: "int", nullable: false),
                    AccessibilityFeatures = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConnectingRooms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ViewType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSmokingAllowed = table.Column<bool>(type: "bit", nullable: false),
                    WifiPassword = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SafeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KeyCardNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Room", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Room_Hotel_HotelId",
                        column: x => x.HotelId,
                        principalSchema: "Core",
                        principalTable: "Hotel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Room_RoomType_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalSchema: "Core",
                        principalTable: "RoomType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Service",
                schema: "Core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Category = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: true),
                    AdvanceBookingRequired = table.Column<bool>(type: "bit", nullable: false),
                    MinAdvanceBookingHours = table.Column<int>(type: "int", nullable: false),
                    MaxAdvanceBookingDays = table.Column<int>(type: "int", nullable: true),
                    RequiresBooking = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsAvailable24x7 = table.Column<bool>(type: "bit", nullable: false),
                    AvailabilitySchedule = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaxSimultaneousBookings = table.Column<int>(type: "int", nullable: true),
                    CancellationPolicy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Instructions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactInfo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Images = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tags = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    SeasonalPricing = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Service", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Service_Hotel_HotelId",
                        column: x => x.HotelId,
                        principalSchema: "Core",
                        principalTable: "Hotel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServiceQualityMetric",
                schema: "Analytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AverageRating = table.Column<decimal>(type: "decimal(3,2)", nullable: false),
                    RoomServiceRating = table.Column<decimal>(type: "decimal(3,2)", nullable: false),
                    HousekeepingRating = table.Column<decimal>(type: "decimal(3,2)", nullable: false),
                    FrontDeskRating = table.Column<decimal>(type: "decimal(3,2)", nullable: false),
                    TotalFeedbacks = table.Column<int>(type: "int", nullable: false),
                    PositiveFeedbacks = table.Column<int>(type: "int", nullable: false),
                    NegativeFeedbacks = table.Column<int>(type: "int", nullable: false),
                    TopComplaints = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TopPraises = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceQualityMetric", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceQualityMetric_Hotel_HotelId",
                        column: x => x.HotelId,
                        principalSchema: "Core",
                        principalTable: "Hotel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SmartAlert",
                schema: "Analytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ActionRequired = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsResolved = table.Column<bool>(type: "bit", nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RelatedEntityId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RelatedEntityType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SmartAlert", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SmartAlert_Hotel_HotelId",
                        column: x => x.HotelId,
                        principalSchema: "Core",
                        principalTable: "Hotel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Staff",
                schema: "Core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HotelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HireDate = table.Column<DateTime>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    HotelId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staff", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Staff_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "Core",
                        principalTable: "Department",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Staff_Hotel_HotelId",
                        column: x => x.HotelId,
                        principalSchema: "Core",
                        principalTable: "Hotel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Staff_Hotel_HotelId1",
                        column: x => x.HotelId1,
                        principalSchema: "Core",
                        principalTable: "Hotel",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Reservation",
                schema: "Core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReservationNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GuestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoomId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualCheckInTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualCheckOutTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NumberOfGuests = table.Column<int>(type: "int", nullable: false),
                    SpecialRequests = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservation_Guest_GuestId",
                        column: x => x.GuestId,
                        principalSchema: "Core",
                        principalTable: "Guest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservation_Room_RoomId",
                        column: x => x.RoomId,
                        principalSchema: "Core",
                        principalTable: "Room",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InventoryTransaction",
                schema: "Analytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InventoryItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    StaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryTransaction_InventoryItem_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalSchema: "Analytics",
                        principalTable: "InventoryItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InventoryTransaction_Staff_StaffId",
                        column: x => x.StaffId,
                        principalSchema: "Core",
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceRequest",
                schema: "Core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RoomId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RequestType = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(450)", nullable: false, defaultValue: "Medium"),
                    Status = table.Column<string>(type: "nvarchar(450)", nullable: false, defaultValue: "Reported"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ReportedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReportedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    AssignedTo = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EstimatedCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ActualCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EstimatedDuration = table.Column<int>(type: "int", nullable: true),
                    ActualDuration = table.Column<int>(type: "int", nullable: true),
                    WorkPerformed = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    PartsUsed = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Vendor = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    VendorContact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    WarrantyInfo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Images = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompletionNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    QualityRating = table.Column<int>(type: "int", nullable: true),
                    FollowUpRequired = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FollowUpDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FollowUpNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancellationReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CancelledBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsEmergency = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    AffectsGuestExperience = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    RecurringIssue = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    PreventiveMaintenance = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    RoomId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceRequest_Hotel_HotelId",
                        column: x => x.HotelId,
                        principalSchema: "Core",
                        principalTable: "Hotel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceRequest_Room_RoomId",
                        column: x => x.RoomId,
                        principalSchema: "Core",
                        principalTable: "Room",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MaintenanceRequest_Room_RoomId1",
                        column: x => x.RoomId1,
                        principalSchema: "Core",
                        principalTable: "Room",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceRequest_Staff_AssignedTo",
                        column: x => x.AssignedTo,
                        principalSchema: "Core",
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MaintenanceRequest_Staff_ReportedBy",
                        column: x => x.ReportedBy,
                        principalSchema: "Core",
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkShift",
                schema: "Core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ShiftType = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false, defaultValue: ""),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkShift", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkShift_Staff_StaffId",
                        column: x => x.StaffId,
                        principalSchema: "Core",
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payment",
                schema: "Core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReservationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaymentType = table.Column<int>(type: "int", nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentReference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AuthorizationCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefundedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefundAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CardLast4Digits = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CardType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentGateway = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GatewayTransactionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GatewayResponse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FailureReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcessedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RefundedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FeeAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExchangeRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OriginalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OriginalCurrency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Method = table.Column<int>(type: "int", nullable: false),
                    ProcessedByStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RefundedByStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payment_Reservation_ReservationId",
                        column: x => x.ReservationId,
                        principalSchema: "Core",
                        principalTable: "Reservation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Payment_Staff_ProcessedByStaffId",
                        column: x => x.ProcessedByStaffId,
                        principalSchema: "Core",
                        principalTable: "Staff",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Payment_Staff_RefundedByStaffId",
                        column: x => x.RefundedByStaffId,
                        principalSchema: "Core",
                        principalTable: "Staff",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ServiceOrder",
                schema: "Core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReservationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceOrder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceOrder_Reservation_ReservationId",
                        column: x => x.ReservationId,
                        principalSchema: "Core",
                        principalTable: "Reservation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ServiceOrder_Service_ServiceId",
                        column: x => x.ServiceId,
                        principalSchema: "Core",
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Invoice",
                schema: "SaaS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubscriptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ExternalInvoiceId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: ""),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaidDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SubTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false, defaultValue: "USD"),
                    PaymentMethodId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PaymentTransactionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FailureReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false, defaultValue: ""),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoice", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InvoiceLineItem",
                schema: "SaaS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PeriodStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PeriodEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceLineItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoiceLineItem_Invoice_InvoiceId",
                        column: x => x.InvoiceId,
                        principalSchema: "SaaS",
                        principalTable: "Invoice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Organization",
                schema: "SaaS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Website = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    ContactPhone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BillingEmail = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TimeZone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "UTC"),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false, defaultValue: "USD"),
                    Language = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "en-US"),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    TrialEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, defaultValue: ""),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: ""),
                    State = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: ""),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: ""),
                    PostalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: ""),
                    SubscriptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Settings = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "{}"),
                    Features = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "{}"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organization", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Subscription",
                schema: "SaaS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubscriptionPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExternalSubscriptionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: ""),
                    ExternalCustomerId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: ""),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrialEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextBillingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false, defaultValue: "USD"),
                    BillingPeriod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AutoRenew = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancellationReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PaymentMethodId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: ""),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false, defaultValue: ""),
                    CurrentHotelCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CurrentUserCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CurrentRoomCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subscription", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subscription_Organization_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "SaaS",
                        principalTable: "Organization",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Subscription_SubscriptionPlan_SubscriptionPlanId",
                        column: x => x.SubscriptionPlanId,
                        principalSchema: "SaaS",
                        principalTable: "SubscriptionPlan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "User",
                schema: "SaaS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    EmailConfirmationToken = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PasswordResetToken = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PasswordResetTokenExpires = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LoginAttempts = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    LockedOutUntil = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TwoFactorSecret = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    TimeZone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "UTC"),
                    Language = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "en-US"),
                    Avatar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Preferences = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PasswordChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_User_Organization_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "SaaS",
                        principalTable: "Organization",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsageRecord",
                schema: "SaaS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubscriptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MetricName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Metadata = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsageRecord", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsageRecord_Subscription_SubscriptionId",
                        column: x => x.SubscriptionId,
                        principalSchema: "SaaS",
                        principalTable: "Subscription",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshToken",
                schema: "SaaS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    RevokedReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevokedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReplacedByToken = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshToken", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshToken_User_RevokedByUserId",
                        column: x => x.RevokedByUserId,
                        principalSchema: "SaaS",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_RefreshToken_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "SaaS",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserPermission",
                schema: "SaaS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermissionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsGranted = table.Column<bool>(type: "bit", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPermission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPermission_Permission_PermissionId",
                        column: x => x.PermissionId,
                        principalSchema: "SaaS",
                        principalTable: "Permission",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserPermission_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "SaaS",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRole",
                schema: "SaaS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRole", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRole_Role_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "SaaS",
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRole_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "SaaS",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserSession",
                schema: "SaaS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserAgent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastActivityAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSession", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserSession_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "SaaS",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DemandPrediction_Confidence",
                schema: "Analytics",
                table: "DemandPrediction",
                column: "Confidence");

            migrationBuilder.CreateIndex(
                name: "IX_DemandPrediction_HotelId",
                schema: "Analytics",
                table: "DemandPrediction",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_DemandPrediction_PredictionDate",
                schema: "Analytics",
                table: "DemandPrediction",
                column: "PredictionDate");

            migrationBuilder.CreateIndex(
                name: "IX_DemandPrediction_TargetDate",
                schema: "Analytics",
                table: "DemandPrediction",
                column: "TargetDate");

            migrationBuilder.CreateIndex(
                name: "IX_Department_ManagerId",
                schema: "Core",
                table: "Department",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "UQ_Department_Name",
                schema: "Core",
                table: "Department",
                column: "Name",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Event_EndDateTime",
                schema: "Events",
                table: "Event",
                column: "EndDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_Event_EventNumber",
                schema: "Events",
                table: "Event",
                column: "EventNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Event_EventSpaceId",
                schema: "Events",
                table: "Event",
                column: "EventSpaceId");

            migrationBuilder.CreateIndex(
                name: "IX_Event_EventSpaceId_StartDateTime_EndDateTime",
                schema: "Events",
                table: "Event",
                columns: new[] { "EventSpaceId", "StartDateTime", "EndDateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Event_HotelId",
                schema: "Events",
                table: "Event",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_Event_OrganizationId",
                schema: "Events",
                table: "Event",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Event_OrganizerId",
                schema: "Events",
                table: "Event",
                column: "OrganizerId");

            migrationBuilder.CreateIndex(
                name: "IX_Event_StartDateTime",
                schema: "Events",
                table: "Event",
                column: "StartDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_Event_StartDateTime_EndDateTime",
                schema: "Events",
                table: "Event",
                columns: new[] { "StartDateTime", "EndDateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Event_Status",
                schema: "Events",
                table: "Event",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Event_Type",
                schema: "Events",
                table: "Event",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_EventAttendee_Email",
                schema: "Events",
                table: "EventAttendee",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_EventAttendee_EventId",
                schema: "Events",
                table: "EventAttendee",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_EventAttendee_EventId_Email",
                schema: "Events",
                table: "EventAttendee",
                columns: new[] { "EventId", "Email" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EventAttendee_QrCode",
                schema: "Events",
                table: "EventAttendee",
                column: "QrCode");

            migrationBuilder.CreateIndex(
                name: "IX_EventAttendee_Status",
                schema: "Events",
                table: "EventAttendee",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_EventEquipment_EventId",
                schema: "Events",
                table: "EventEquipment",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_EventEquipment_EventSpaceEquipmentId",
                schema: "Events",
                table: "EventEquipment",
                column: "EventSpaceEquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_EventEquipment_Status",
                schema: "Events",
                table: "EventEquipment",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_EventPayment_EventId",
                schema: "Events",
                table: "EventPayment",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_EventPayment_PaymentDate",
                schema: "Events",
                table: "EventPayment",
                column: "PaymentDate");

            migrationBuilder.CreateIndex(
                name: "IX_EventPayment_Reference",
                schema: "Events",
                table: "EventPayment",
                column: "Reference");

            migrationBuilder.CreateIndex(
                name: "IX_EventPayment_RefundForPaymentId",
                schema: "Events",
                table: "EventPayment",
                column: "RefundForPaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_EventPayment_Status",
                schema: "Events",
                table: "EventPayment",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_EventPayment_TransactionId",
                schema: "Events",
                table: "EventPayment",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_EventService_Category",
                schema: "Events",
                table: "EventService",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_EventService_EventId",
                schema: "Events",
                table: "EventService",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_EventService_ServiceDate",
                schema: "Events",
                table: "EventService",
                column: "ServiceDate");

            migrationBuilder.CreateIndex(
                name: "IX_EventService_Status",
                schema: "Events",
                table: "EventService",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpace_ComfortableCapacity",
                schema: "Events",
                table: "EventSpace",
                column: "ComfortableCapacity");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpace_HotelId",
                schema: "Events",
                table: "EventSpace",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpace_IsActive",
                schema: "Events",
                table: "EventSpace",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpace_MaxCapacity",
                schema: "Events",
                table: "EventSpace",
                column: "MaxCapacity");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpace_Name",
                schema: "Events",
                table: "EventSpace",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpace_OrganizationId",
                schema: "Events",
                table: "EventSpace",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpace_Type",
                schema: "Events",
                table: "EventSpace",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpaceEquipment_Category",
                schema: "Events",
                table: "EventSpaceEquipment",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpaceEquipment_EventSpaceId",
                schema: "Events",
                table: "EventSpaceEquipment",
                column: "EventSpaceId");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpaceEquipment_IsActive",
                schema: "Events",
                table: "EventSpaceEquipment",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpaceUnavailability_EndDateTime",
                schema: "Events",
                table: "EventSpaceUnavailability",
                column: "EndDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpaceUnavailability_EventSpaceId",
                schema: "Events",
                table: "EventSpaceUnavailability",
                column: "EventSpaceId");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpaceUnavailability_IsActive",
                schema: "Events",
                table: "EventSpaceUnavailability",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpaceUnavailability_StartDateTime",
                schema: "Events",
                table: "EventSpaceUnavailability",
                column: "StartDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_EventSpaceUnavailability_StartDateTime_EndDateTime",
                schema: "Events",
                table: "EventSpaceUnavailability",
                columns: new[] { "StartDateTime", "EndDateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_EventSpaceUnavailability_Type",
                schema: "Events",
                table: "EventSpaceUnavailability",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_Guest_IdentificationNumber",
                schema: "Core",
                table: "Guest",
                column: "IdentificationNumber",
                filter: "[IdentificationNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Guest_IsBlacklisted",
                schema: "Core",
                table: "Guest",
                column: "IsBlacklisted");

            migrationBuilder.CreateIndex(
                name: "IX_Guest_IsVIP",
                schema: "Core",
                table: "Guest",
                column: "IsVIP");

            migrationBuilder.CreateIndex(
                name: "IX_Guest_LastName_FirstName",
                schema: "Core",
                table: "Guest",
                columns: new[] { "LastName", "FirstName" });

            migrationBuilder.CreateIndex(
                name: "IX_Guest_LastStayDate",
                schema: "Core",
                table: "Guest",
                column: "LastStayDate");

            migrationBuilder.CreateIndex(
                name: "IX_Guest_LoyaltyLevel",
                schema: "Core",
                table: "Guest",
                column: "LoyaltyLevel");

            migrationBuilder.CreateIndex(
                name: "IX_Guest_LoyaltyPoints",
                schema: "Core",
                table: "Guest",
                column: "LoyaltyPoints");

            migrationBuilder.CreateIndex(
                name: "IX_Guest_OrganizationId",
                schema: "Core",
                table: "Guest",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Guest_OrganizationId_LoyaltyLevel",
                schema: "Core",
                table: "Guest",
                columns: new[] { "OrganizationId", "LoyaltyLevel" },
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Guest_PassportNumber",
                schema: "Core",
                table: "Guest",
                column: "PassportNumber",
                filter: "[PassportNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Guest_Phone",
                schema: "Core",
                table: "Guest",
                column: "Phone");

            migrationBuilder.CreateIndex(
                name: "IX_Guest_TotalStays",
                schema: "Core",
                table: "Guest",
                column: "TotalStays");

            migrationBuilder.CreateIndex(
                name: "UQ_Guest_OrganizationId_Email",
                schema: "Core",
                table: "Guest",
                columns: new[] { "OrganizationId", "Email" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_GuestAnalytic_GuestId",
                schema: "Analytics",
                table: "GuestAnalytic",
                column: "GuestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GuestAnalytic_LastAnalyzed",
                schema: "Analytics",
                table: "GuestAnalytic",
                column: "LastAnalyzed");

            migrationBuilder.CreateIndex(
                name: "IX_GuestFeedback_OverallRating",
                schema: "Analytics",
                table: "GuestFeedback",
                column: "OverallRating");

            migrationBuilder.CreateIndex(
                name: "IX_GuestFeedback_ReservationId",
                schema: "Analytics",
                table: "GuestFeedback",
                column: "ReservationId");

            migrationBuilder.CreateIndex(
                name: "IX_GuestFeedback_Sentiment",
                schema: "Analytics",
                table: "GuestFeedback",
                column: "Sentiment");

            migrationBuilder.CreateIndex(
                name: "IX_GuestFeedback_SubmittedAt",
                schema: "Analytics",
                table: "GuestFeedback",
                column: "SubmittedAt");

            migrationBuilder.CreateIndex(
                name: "IX_GuestPreference_GuestId",
                schema: "Core",
                table: "GuestPreference",
                column: "GuestId");

            migrationBuilder.CreateIndex(
                name: "IX_Hotel_City",
                schema: "Core",
                table: "Hotel",
                column: "City");

            migrationBuilder.CreateIndex(
                name: "IX_Hotel_Country",
                schema: "Core",
                table: "Hotel",
                column: "Country");

            migrationBuilder.CreateIndex(
                name: "IX_Hotel_IsActive",
                schema: "Core",
                table: "Hotel",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Hotel_OrganizationId",
                schema: "Core",
                table: "Hotel",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Hotel_OrganizationId_IsActive",
                schema: "Core",
                table: "Hotel",
                columns: new[] { "OrganizationId", "IsActive" },
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Hotel_StarRating",
                schema: "Core",
                table: "Hotel",
                column: "StarRating");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItem_Category",
                schema: "Analytics",
                table: "InventoryItem",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItem_CurrentStock",
                schema: "Analytics",
                table: "InventoryItem",
                column: "CurrentStock");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItem_HotelId",
                schema: "Analytics",
                table: "InventoryItem",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItem_SKU",
                schema: "Analytics",
                table: "InventoryItem",
                column: "SKU",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransaction_InventoryItemId",
                schema: "Analytics",
                table: "InventoryTransaction",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransaction_StaffId",
                schema: "Analytics",
                table: "InventoryTransaction",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransaction_TransactionDate",
                schema: "Analytics",
                table: "InventoryTransaction",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransaction_Type",
                schema: "Analytics",
                table: "InventoryTransaction",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_DueDate",
                schema: "SaaS",
                table: "Invoice",
                column: "DueDate");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_IssueDate",
                schema: "SaaS",
                table: "Invoice",
                column: "IssueDate");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_PaidDate",
                schema: "SaaS",
                table: "Invoice",
                column: "PaidDate");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_PaymentTransactionId",
                schema: "SaaS",
                table: "Invoice",
                column: "PaymentTransactionId",
                filter: "[PaymentTransactionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_Status",
                schema: "SaaS",
                table: "Invoice",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_SubscriptionId",
                schema: "SaaS",
                table: "Invoice",
                column: "SubscriptionId");

            migrationBuilder.CreateIndex(
                name: "UQ_Invoice_ExternalInvoiceId",
                schema: "SaaS",
                table: "Invoice",
                column: "ExternalInvoiceId",
                unique: true,
                filter: "[ExternalInvoiceId] != '' AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "UQ_Invoice_InvoiceNumber",
                schema: "SaaS",
                table: "Invoice",
                column: "InvoiceNumber",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceLineItem_InvoiceId",
                schema: "SaaS",
                table: "InvoiceLineItem",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceLineItem_PeriodEnd",
                schema: "SaaS",
                table: "InvoiceLineItem",
                column: "PeriodEnd");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceLineItem_PeriodStart",
                schema: "SaaS",
                table: "InvoiceLineItem",
                column: "PeriodStart");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequest_AffectsGuestExperience",
                schema: "Core",
                table: "MaintenanceRequest",
                column: "AffectsGuestExperience");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequest_AssignedTo",
                schema: "Core",
                table: "MaintenanceRequest",
                column: "AssignedTo");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequest_HotelId",
                schema: "Core",
                table: "MaintenanceRequest",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequest_IsEmergency",
                schema: "Core",
                table: "MaintenanceRequest",
                column: "IsEmergency");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequest_Priority",
                schema: "Core",
                table: "MaintenanceRequest",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequest_ReportedAt",
                schema: "Core",
                table: "MaintenanceRequest",
                column: "ReportedAt");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequest_ReportedBy",
                schema: "Core",
                table: "MaintenanceRequest",
                column: "ReportedBy");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequest_RequestType",
                schema: "Core",
                table: "MaintenanceRequest",
                column: "RequestType");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequest_RoomId",
                schema: "Core",
                table: "MaintenanceRequest",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequest_RoomId1",
                schema: "Core",
                table: "MaintenanceRequest",
                column: "RoomId1");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequest_Status",
                schema: "Core",
                table: "MaintenanceRequest",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "UQ_MaintenanceRequest_RequestNumber",
                schema: "Core",
                table: "MaintenanceRequest",
                column: "RequestNumber",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_OccupancyAnalytic_Date",
                schema: "Analytics",
                table: "OccupancyAnalytic",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_OccupancyAnalytic_HotelId",
                schema: "Analytics",
                table: "OccupancyAnalytic",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationalMetric_Date",
                schema: "Analytics",
                table: "OperationalMetric",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_OperationalMetric_HotelId",
                schema: "Analytics",
                table: "OperationalMetric",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationalMetric_StaffEfficiencyScore",
                schema: "Analytics",
                table: "OperationalMetric",
                column: "StaffEfficiencyScore");

            migrationBuilder.CreateIndex(
                name: "IX_Organization_ContactEmail",
                schema: "SaaS",
                table: "Organization",
                column: "ContactEmail");

            migrationBuilder.CreateIndex(
                name: "IX_Organization_Status",
                schema: "SaaS",
                table: "Organization",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Organization_SubscriptionId",
                schema: "SaaS",
                table: "Organization",
                column: "SubscriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_Organization_TrialEndDate",
                schema: "SaaS",
                table: "Organization",
                column: "TrialEndDate",
                filter: "[TrialEndDate] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UQ_Organization_Name",
                schema: "SaaS",
                table: "Organization",
                column: "Name",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_ProcessedByStaffId",
                schema: "Core",
                table: "Payment",
                column: "ProcessedByStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_RefundedByStaffId",
                schema: "Core",
                table: "Payment",
                column: "RefundedByStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_ReservationId",
                schema: "Core",
                table: "Payment",
                column: "ReservationId");

            migrationBuilder.CreateIndex(
                name: "IX_Permission_Category",
                schema: "SaaS",
                table: "Permission",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_Permission_IsActive",
                schema: "SaaS",
                table: "Permission",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "UQ_Permission_Name",
                schema: "SaaS",
                table: "Permission",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PricingRecommendation_Date",
                schema: "Analytics",
                table: "PricingRecommendation",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_PricingRecommendation_IsApplied",
                schema: "Analytics",
                table: "PricingRecommendation",
                column: "IsApplied");

            migrationBuilder.CreateIndex(
                name: "IX_PricingRecommendation_RoomTypeId",
                schema: "Analytics",
                table: "PricingRecommendation",
                column: "RoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshToken_ExpiresAt",
                schema: "SaaS",
                table: "RefreshToken",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshToken_IsRevoked",
                schema: "SaaS",
                table: "RefreshToken",
                column: "IsRevoked");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshToken_RevokedAt",
                schema: "SaaS",
                table: "RefreshToken",
                column: "RevokedAt",
                filter: "[RevokedAt] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshToken_RevokedByUserId",
                schema: "SaaS",
                table: "RefreshToken",
                column: "RevokedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshToken_UserId",
                schema: "SaaS",
                table: "RefreshToken",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UQ_RefreshToken_Token",
                schema: "SaaS",
                table: "RefreshToken",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservation_GuestId",
                schema: "Core",
                table: "Reservation",
                column: "GuestId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservation_RoomId",
                schema: "Core",
                table: "Reservation",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_RevenueAnalytic_Date",
                schema: "Analytics",
                table: "RevenueAnalytic",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_RevenueAnalytic_HotelId",
                schema: "Analytics",
                table: "RevenueAnalytic",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_Role_IsActive",
                schema: "SaaS",
                table: "Role",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Role_IsSystemRole",
                schema: "SaaS",
                table: "Role",
                column: "IsSystemRole");

            migrationBuilder.CreateIndex(
                name: "UQ_Role_Name",
                schema: "SaaS",
                table: "Role",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolePermission_PermissionId",
                schema: "SaaS",
                table: "RolePermission",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermission_RoleId",
                schema: "SaaS",
                table: "RolePermission",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Room_HotelId",
                schema: "Core",
                table: "Room",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_Room_RoomTypeId",
                schema: "Core",
                table: "Room",
                column: "RoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Service_HotelId",
                schema: "Core",
                table: "Service",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceOrder_ReservationId",
                schema: "Core",
                table: "ServiceOrder",
                column: "ReservationId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceOrder_ServiceId",
                schema: "Core",
                table: "ServiceOrder",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceQualityMetric_AverageRating",
                schema: "Analytics",
                table: "ServiceQualityMetric",
                column: "AverageRating");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceQualityMetric_Date",
                schema: "Analytics",
                table: "ServiceQualityMetric",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceQualityMetric_HotelId",
                schema: "Analytics",
                table: "ServiceQualityMetric",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_SmartAlert_CreatedAt",
                schema: "Analytics",
                table: "SmartAlert",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SmartAlert_HotelId",
                schema: "Analytics",
                table: "SmartAlert",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_SmartAlert_IsResolved",
                schema: "Analytics",
                table: "SmartAlert",
                column: "IsResolved");

            migrationBuilder.CreateIndex(
                name: "IX_SmartAlert_Severity",
                schema: "Analytics",
                table: "SmartAlert",
                column: "Severity");

            migrationBuilder.CreateIndex(
                name: "IX_SmartAlert_Type",
                schema: "Analytics",
                table: "SmartAlert",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_DepartmentId",
                schema: "Core",
                table: "Staff",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_HireDate",
                schema: "Core",
                table: "Staff",
                column: "HireDate");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_HotelId",
                schema: "Core",
                table: "Staff",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_HotelId1",
                schema: "Core",
                table: "Staff",
                column: "HotelId1");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_IsActive",
                schema: "Core",
                table: "Staff",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_LastName_FirstName",
                schema: "Core",
                table: "Staff",
                columns: new[] { "LastName", "FirstName" });

            migrationBuilder.CreateIndex(
                name: "IX_Staff_Role",
                schema: "Core",
                table: "Staff",
                column: "Role");

            migrationBuilder.CreateIndex(
                name: "UQ_Staff_Email",
                schema: "Core",
                table: "Staff",
                column: "Email",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "UQ_Staff_EmployeeNumber",
                schema: "Core",
                table: "Staff",
                column: "EmployeeNumber",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Subscription_ExternalCustomerId",
                schema: "SaaS",
                table: "Subscription",
                column: "ExternalCustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Subscription_NextBillingDate",
                schema: "SaaS",
                table: "Subscription",
                column: "NextBillingDate");

            migrationBuilder.CreateIndex(
                name: "IX_Subscription_OrganizationId",
                schema: "SaaS",
                table: "Subscription",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Subscription_OrganizationId_Status",
                schema: "SaaS",
                table: "Subscription",
                columns: new[] { "OrganizationId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Subscription_Status",
                schema: "SaaS",
                table: "Subscription",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Subscription_SubscriptionPlanId",
                schema: "SaaS",
                table: "Subscription",
                column: "SubscriptionPlanId");

            migrationBuilder.CreateIndex(
                name: "UQ_Subscription_ExternalSubscriptionId",
                schema: "SaaS",
                table: "Subscription",
                column: "ExternalSubscriptionId",
                unique: true,
                filter: "[ExternalSubscriptionId] != '' AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_UsageRecord_MetricName",
                schema: "SaaS",
                table: "UsageRecord",
                column: "MetricName");

            migrationBuilder.CreateIndex(
                name: "IX_UsageRecord_RecordedAt",
                schema: "SaaS",
                table: "UsageRecord",
                column: "RecordedAt");

            migrationBuilder.CreateIndex(
                name: "IX_UsageRecord_SubscriptionId",
                schema: "SaaS",
                table: "UsageRecord",
                column: "SubscriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_UsageRecord_SubscriptionId_MetricName_RecordedAt",
                schema: "SaaS",
                table: "UsageRecord",
                columns: new[] { "SubscriptionId", "MetricName", "RecordedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_User_EmailConfirmed",
                schema: "SaaS",
                table: "User",
                column: "EmailConfirmed");

            migrationBuilder.CreateIndex(
                name: "IX_User_LastLoginAt",
                schema: "SaaS",
                table: "User",
                column: "LastLoginAt");

            migrationBuilder.CreateIndex(
                name: "IX_User_OrganizationId",
                schema: "SaaS",
                table: "User",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_User_OrganizationId_Status",
                schema: "SaaS",
                table: "User",
                columns: new[] { "OrganizationId", "Status" },
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_User_Status",
                schema: "SaaS",
                table: "User",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "UQ_User_Email",
                schema: "SaaS",
                table: "User",
                column: "Email",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermission_PermissionId",
                schema: "SaaS",
                table: "UserPermission",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermission_UserId",
                schema: "SaaS",
                table: "UserPermission",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRole_ExpiresAt",
                schema: "SaaS",
                table: "UserRole",
                column: "ExpiresAt",
                filter: "[ExpiresAt] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserRole_RoleId",
                schema: "SaaS",
                table: "UserRole",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRole_UserId",
                schema: "SaaS",
                table: "UserRole",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UQ_UserRole_UserId_RoleId",
                schema: "SaaS",
                table: "UserRole",
                columns: new[] { "UserId", "RoleId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_UserSession_UserId",
                schema: "SaaS",
                table: "UserSession",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkShift_ShiftType",
                schema: "Core",
                table: "WorkShift",
                column: "ShiftType");

            migrationBuilder.CreateIndex(
                name: "IX_WorkShift_StaffId",
                schema: "Core",
                table: "WorkShift",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkShift_StaffId_StartTime",
                schema: "Core",
                table: "WorkShift",
                columns: new[] { "StaffId", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkShift_StartTime",
                schema: "Core",
                table: "WorkShift",
                column: "StartTime");

            migrationBuilder.AddForeignKey(
                name: "FK_DemandPrediction_Hotel_HotelId",
                schema: "Analytics",
                table: "DemandPrediction",
                column: "HotelId",
                principalSchema: "Core",
                principalTable: "Hotel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Department_Staff_ManagerId",
                schema: "Core",
                table: "Department",
                column: "ManagerId",
                principalSchema: "Core",
                principalTable: "Staff",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Event_EventSpace_EventSpaceId",
                schema: "Events",
                table: "Event",
                column: "EventSpaceId",
                principalSchema: "Events",
                principalTable: "EventSpace",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Event_Hotel_HotelId",
                schema: "Events",
                table: "Event",
                column: "HotelId",
                principalSchema: "Core",
                principalTable: "Hotel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EventEquipment_EventSpaceEquipment_EventSpaceEquipmentId",
                schema: "Events",
                table: "EventEquipment",
                column: "EventSpaceEquipmentId",
                principalSchema: "Events",
                principalTable: "EventSpaceEquipment",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EventSpace_Hotel_HotelId",
                schema: "Events",
                table: "EventSpace",
                column: "HotelId",
                principalSchema: "Core",
                principalTable: "Hotel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GuestFeedback_Reservation_ReservationId",
                schema: "Analytics",
                table: "GuestFeedback",
                column: "ReservationId",
                principalSchema: "Core",
                principalTable: "Reservation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Hotel_Organization_OrganizationId",
                schema: "Core",
                table: "Hotel",
                column: "OrganizationId",
                principalSchema: "SaaS",
                principalTable: "Organization",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoice_Subscription_SubscriptionId",
                schema: "SaaS",
                table: "Invoice",
                column: "SubscriptionId",
                principalSchema: "SaaS",
                principalTable: "Subscription",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Organization_Subscription_SubscriptionId",
                schema: "SaaS",
                table: "Organization",
                column: "SubscriptionId",
                principalSchema: "SaaS",
                principalTable: "Subscription",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Staff_Hotel_HotelId",
                schema: "Core",
                table: "Staff");

            migrationBuilder.DropForeignKey(
                name: "FK_Staff_Hotel_HotelId1",
                schema: "Core",
                table: "Staff");

            migrationBuilder.DropForeignKey(
                name: "FK_Department_Staff_ManagerId",
                schema: "Core",
                table: "Department");

            migrationBuilder.DropForeignKey(
                name: "FK_Subscription_Organization_OrganizationId",
                schema: "SaaS",
                table: "Subscription");

            migrationBuilder.DropTable(
                name: "DemandPrediction",
                schema: "Analytics");

            migrationBuilder.DropTable(
                name: "EventAttendee",
                schema: "Events");

            migrationBuilder.DropTable(
                name: "EventEquipment",
                schema: "Events");

            migrationBuilder.DropTable(
                name: "EventPayment",
                schema: "Events");

            migrationBuilder.DropTable(
                name: "EventService",
                schema: "Events");

            migrationBuilder.DropTable(
                name: "EventSpaceUnavailability",
                schema: "Events");

            migrationBuilder.DropTable(
                name: "GuestAnalytic",
                schema: "Analytics");

            migrationBuilder.DropTable(
                name: "GuestFeedback",
                schema: "Analytics");

            migrationBuilder.DropTable(
                name: "GuestPreference",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "InventoryTransaction",
                schema: "Analytics");

            migrationBuilder.DropTable(
                name: "InvoiceLineItem",
                schema: "SaaS");

            migrationBuilder.DropTable(
                name: "MaintenanceRequest",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "OccupancyAnalytic",
                schema: "Analytics");

            migrationBuilder.DropTable(
                name: "OperationalMetric",
                schema: "Analytics");

            migrationBuilder.DropTable(
                name: "Payment",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "PricingRecommendation",
                schema: "Analytics");

            migrationBuilder.DropTable(
                name: "RefreshToken",
                schema: "SaaS");

            migrationBuilder.DropTable(
                name: "RevenueAnalytic",
                schema: "Analytics");

            migrationBuilder.DropTable(
                name: "RolePermission",
                schema: "SaaS");

            migrationBuilder.DropTable(
                name: "ServiceOrder",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "ServiceQualityMetric",
                schema: "Analytics");

            migrationBuilder.DropTable(
                name: "SmartAlert",
                schema: "Analytics");

            migrationBuilder.DropTable(
                name: "UsageRecord",
                schema: "SaaS");

            migrationBuilder.DropTable(
                name: "UserPermission",
                schema: "SaaS");

            migrationBuilder.DropTable(
                name: "UserRole",
                schema: "SaaS");

            migrationBuilder.DropTable(
                name: "UserSession",
                schema: "SaaS");

            migrationBuilder.DropTable(
                name: "WorkShift",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "EventSpaceEquipment",
                schema: "Events");

            migrationBuilder.DropTable(
                name: "Event",
                schema: "Events");

            migrationBuilder.DropTable(
                name: "InventoryItem",
                schema: "Analytics");

            migrationBuilder.DropTable(
                name: "Invoice",
                schema: "SaaS");

            migrationBuilder.DropTable(
                name: "Reservation",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "Service",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "Permission",
                schema: "SaaS");

            migrationBuilder.DropTable(
                name: "Role",
                schema: "SaaS");

            migrationBuilder.DropTable(
                name: "User",
                schema: "SaaS");

            migrationBuilder.DropTable(
                name: "EventSpace",
                schema: "Events");

            migrationBuilder.DropTable(
                name: "Guest",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "Room",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "RoomType",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "Hotel",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "Staff",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "Department",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "Organization",
                schema: "SaaS");

            migrationBuilder.DropTable(
                name: "Subscription",
                schema: "SaaS");

            migrationBuilder.DropTable(
                name: "SubscriptionPlan",
                schema: "SaaS");
        }
    }
}
