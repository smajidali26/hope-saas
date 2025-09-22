using Hope.Application.Common.Interfaces;
using Hope.Core.Common;
using Hope.Core.Entities;
using Hope.Core.Entities.Analytics;
using Hope.Core.Entities.Events;
using Hope.Core.Entities.SaaS;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Hope.Infrastructure.Data;

/// <summary>
/// Entity Framework DbContext for the Hope application with multi-tenancy support
/// </summary>
public class HopeDbContext : DbContext
{
    private readonly ITenantContext _tenantContext;

    public HopeDbContext(DbContextOptions<HopeDbContext> options, ITenantContext tenantContext) : base(options)
    {
        _tenantContext = tenantContext;
    }

    // SaaS Entities - Updated to singular naming
    public DbSet<Organization> Organizations { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;
    public DbSet<Permission> Permissions { get; set; } = null!;
    public DbSet<UserRole> UserRoles { get; set; } = null!;
    public DbSet<RolePermission> RolePermissions { get; set; } = null!;
    public DbSet<UserPermission> UserPermissions { get; set; } = null!;
    public DbSet<UserSession> UserSessions { get; set; } = null!;
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; } = null!;
    public DbSet<Subscription> Subscriptions { get; set; } = null!;
    public DbSet<Invoice> Invoices { get; set; } = null!;
    public DbSet<InvoiceLineItem> InvoiceLineItems { get; set; } = null!;
    public DbSet<UsageRecord> UsageRecords { get; set; } = null!;

    // Core Entities - Updated to singular naming
    public DbSet<Hotel> Hotels { get; set; } = null!;
    public DbSet<Room> Rooms { get; set; } = null!;
    public DbSet<RoomType> RoomTypes { get; set; } = null!;
    public DbSet<Guest> Guests { get; set; } = null!;
    public DbSet<GuestPreference> GuestPreferences { get; set; } = null!;
    public DbSet<Reservation> Reservations { get; set; } = null!;
    public DbSet<Staff> Staff { get; set; } = null!;
    public DbSet<Department> Departments { get; set; } = null!;
    public DbSet<WorkShift> WorkShifts { get; set; } = null!;
    public DbSet<Service> Services { get; set; } = null!;
    public DbSet<ServiceOrder> ServiceOrders { get; set; } = null!;
    public DbSet<Payment> Payments { get; set; } = null!;
    public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; } = null!;

    // Analytics Entities - Updated to singular naming
    public DbSet<GuestAnalytics> GuestAnalytics { get; set; } = null!;
    public DbSet<RevenueAnalytics> RevenueAnalytics { get; set; } = null!;
    public DbSet<OccupancyAnalytics> OccupancyAnalytics { get; set; } = null!;
    public DbSet<DemandPrediction> DemandPredictions { get; set; } = null!;
    public DbSet<PricingRecommendation> PricingRecommendations { get; set; } = null!;
    public DbSet<GuestFeedback> GuestFeedbacks { get; set; } = null!;
    public DbSet<ServiceQualityMetrics> ServiceQualityMetrics { get; set; } = null!;
    public DbSet<OperationalMetrics> OperationalMetrics { get; set; } = null!;
    public DbSet<SmartAlert> SmartAlerts { get; set; } = null!;
    public DbSet<InventoryItem> InventoryItems { get; set; } = null!;
    public DbSet<InventoryTransaction> InventoryTransactions { get; set; } = null!;

    // Event Management Entities - Updated to singular naming
    public DbSet<EventSpace> EventSpaces { get; set; } = null!;
    public DbSet<Event> Events { get; set; } = null!;
    public DbSet<EventService> EventServices { get; set; } = null!;
    public DbSet<EventAttendee> EventAttendees { get; set; } = null!;
    public DbSet<EventEquipment> EventEquipment { get; set; } = null!;
    public DbSet<EventPayment> EventPayments { get; set; } = null!;
    public DbSet<EventSpaceEquipment> EventSpaceEquipment { get; set; } = null!;
    public DbSet<EventSpaceUnavailability> EventSpaceUnavailabilities { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HopeDbContext).Assembly);

        // Configure table names to use singular convention
        ConfigureSingularTableNames(modelBuilder);

        // Configure multi-tenant global query filters
        ConfigureGlobalFilters(modelBuilder);
    }

    private void ConfigureSingularTableNames(ModelBuilder modelBuilder)
    {
        // SaaS Schema - Map to singular table names
        modelBuilder.Entity<Organization>().ToTable("Organization", "SaaS");
        modelBuilder.Entity<User>().ToTable("User", "SaaS");
        modelBuilder.Entity<Role>().ToTable("Role", "SaaS");
        modelBuilder.Entity<Permission>().ToTable("Permission", "SaaS");
        modelBuilder.Entity<UserRole>().ToTable("UserRole", "SaaS");
        modelBuilder.Entity<RolePermission>().ToTable("RolePermission", "SaaS");
        modelBuilder.Entity<UserPermission>().ToTable("UserPermission", "SaaS");
        modelBuilder.Entity<UserSession>().ToTable("UserSession", "SaaS");
        modelBuilder.Entity<RefreshToken>().ToTable("RefreshToken", "SaaS");
        modelBuilder.Entity<SubscriptionPlan>().ToTable("SubscriptionPlan", "SaaS");
        modelBuilder.Entity<Subscription>().ToTable("Subscription", "SaaS");
        modelBuilder.Entity<Invoice>().ToTable("Invoice", "SaaS");
        modelBuilder.Entity<InvoiceLineItem>().ToTable("InvoiceLineItem", "SaaS");
        modelBuilder.Entity<UsageRecord>().ToTable("UsageRecord", "SaaS");

        // Core Schema - Map to singular table names
        modelBuilder.Entity<Hotel>().ToTable("Hotel", "Core");
        modelBuilder.Entity<Room>().ToTable("Room", "Core");
        modelBuilder.Entity<RoomType>().ToTable("RoomType", "Core");
        modelBuilder.Entity<Guest>().ToTable("Guest", "Core");
        modelBuilder.Entity<GuestPreference>().ToTable("GuestPreference", "Core");
        modelBuilder.Entity<Reservation>().ToTable("Reservation", "Core");
        modelBuilder.Entity<Staff>().ToTable("Staff", "Core");
        modelBuilder.Entity<Department>().ToTable("Department", "Core");
        modelBuilder.Entity<WorkShift>().ToTable("WorkShift", "Core");
        modelBuilder.Entity<Service>().ToTable("Service", "Core");
        modelBuilder.Entity<ServiceOrder>().ToTable("ServiceOrder", "Core");
        modelBuilder.Entity<Payment>().ToTable("Payment", "Core");
        modelBuilder.Entity<MaintenanceRequest>().ToTable("MaintenanceRequest", "Core");

        // Events Schema - Map to singular table names
        modelBuilder.Entity<EventSpace>().ToTable("EventSpace", "Events");
        modelBuilder.Entity<Event>().ToTable("Event", "Events");
        modelBuilder.Entity<EventAttendee>().ToTable("EventAttendee", "Events");
        modelBuilder.Entity<EventService>().ToTable("EventService", "Events");
        modelBuilder.Entity<EventEquipment>().ToTable("EventEquipment", "Events");
        modelBuilder.Entity<EventPayment>().ToTable("EventPayment", "Events");
        modelBuilder.Entity<EventSpaceEquipment>().ToTable("EventSpaceEquipment", "Events");
        modelBuilder.Entity<EventSpaceUnavailability>().ToTable("EventSpaceUnavailability", "Events");

        // Analytics Schema - Map to singular table names
        modelBuilder.Entity<GuestAnalytics>().ToTable("GuestAnalytic", "Analytics");
        modelBuilder.Entity<RevenueAnalytics>().ToTable("RevenueAnalytic", "Analytics");
        modelBuilder.Entity<OccupancyAnalytics>().ToTable("OccupancyAnalytic", "Analytics");
        modelBuilder.Entity<DemandPrediction>().ToTable("DemandPrediction", "Analytics");
        modelBuilder.Entity<PricingRecommendation>().ToTable("PricingRecommendation", "Analytics");
        modelBuilder.Entity<GuestFeedback>().ToTable("GuestFeedback", "Analytics");
        modelBuilder.Entity<ServiceQualityMetrics>().ToTable("ServiceQualityMetric", "Analytics");
        modelBuilder.Entity<OperationalMetrics>().ToTable("OperationalMetric", "Analytics");
        modelBuilder.Entity<SmartAlert>().ToTable("SmartAlert", "Analytics");
        modelBuilder.Entity<InventoryItem>().ToTable("InventoryItem", "Analytics");
        modelBuilder.Entity<InventoryTransaction>().ToTable("InventoryTransaction", "Analytics");
    }

    private void ConfigureGlobalFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(AuditableEntity).IsAssignableFrom(entityType.ClrType))
            {
                ConfigureSoftDeleteFilter(modelBuilder, entityType);
            }

            if (typeof(TenantAuditableEntity).IsAssignableFrom(entityType.ClrType))
            {
                ConfigureTenantFilter(modelBuilder, entityType);
            }
        }
    }

    private void ConfigureSoftDeleteFilter(ModelBuilder modelBuilder, Microsoft.EntityFrameworkCore.Metadata.IMutableEntityType entityType)
    {
        var parameter = Expression.Parameter(entityType.ClrType, "entity");
        var isDeletedProperty = Expression.Property(parameter, nameof(AuditableEntity.IsDeleted));
        var condition = Expression.Equal(isDeletedProperty, Expression.Constant(false));
        var lambda = Expression.Lambda(condition, parameter);
        
        modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
    }

    private void ConfigureTenantFilter(ModelBuilder modelBuilder, Microsoft.EntityFrameworkCore.Metadata.IMutableEntityType entityType)
    {
        // Only apply tenant filters when we have a valid tenant context
        if (_tenantContext?.HasTenant != true || !_tenantContext.OrganizationId.HasValue)
            return;

        var parameter = Expression.Parameter(entityType.ClrType, "entity");
        
        // Tenant condition
        var orgIdProperty = Expression.Property(parameter, nameof(TenantAuditableEntity.OrganizationId));
        var tenantCondition = Expression.Equal(orgIdProperty, Expression.Constant(_tenantContext.OrganizationId.Value));
        
        // Soft delete condition
        var isDeletedProperty = Expression.Property(parameter, nameof(TenantAuditableEntity.IsDeleted));
        var deleteCondition = Expression.Equal(isDeletedProperty, Expression.Constant(false));
        
        // Combine conditions
        var combinedCondition = Expression.AndAlso(tenantCondition, deleteCondition);
        var lambda = Expression.Lambda(combinedCondition, parameter);
        
        modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Handle audit fields and tenant context
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    // TODO: Set CreatedBy from current user context
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    // TODO: Set UpdatedBy from current user context
                    break;
            }
        }

        // Handle tenant context for tenant-aware entities
        foreach (var entry in ChangeTracker.Entries<TenantAuditableEntity>())
        {
            if (entry.State == EntityState.Added && _tenantContext.HasTenant)
            {
                entry.Entity.OrganizationId = _tenantContext.OrganizationId!.Value;
            }
        }

        // Handle domain events
        var domainEvents = ChangeTracker.Entries<IAggregateRoot>()
            .SelectMany(x => x.Entity.DomainEvents)
            .ToList();

        var result = await base.SaveChangesAsync(cancellationToken);

        // Clear domain events after successful save
        foreach (var entry in ChangeTracker.Entries<IAggregateRoot>())
        {
            entry.Entity.ClearDomainEvents();
        }

        // TODO: Publish domain events to event bus

        return result;
    }
}