using Hope.Core.Entities.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Events;

/// <summary>
/// Entity configuration for Event
/// </summary>
public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("Events", "Events");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.EventNumber)
            .IsRequired()
            .HasMaxLength(20);
            
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(x => x.Description)
            .HasMaxLength(1000);
            
        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(50);
            
        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
            
        builder.Property(x => x.BasePrice)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.ServiceCharges)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.TaxAmount)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.TotalCost)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.PaidAmount)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.SpecialRequirements)
            .HasMaxLength(2000);
            
        builder.Property(x => x.CateringRequirements)
            .HasMaxLength(2000);
            
        builder.Property(x => x.TechnicalRequirements)
            .HasMaxLength(2000);
            
        builder.Property(x => x.ContactPersonName)
            .HasMaxLength(100);
            
        builder.Property(x => x.ContactPersonEmail)
            .HasMaxLength(255);
            
        builder.Property(x => x.ContactPersonPhone)
            .HasMaxLength(20);
            
        builder.Property(x => x.InternalNotes)
            .HasMaxLength(2000);
            
        builder.Property(x => x.ContractTerms)
            .HasMaxLength(5000);
            
        builder.Property(x => x.CancellationReason)
            .HasMaxLength(500);

        // Indexes
        builder.HasIndex(x => x.EventNumber).IsUnique();
        builder.HasIndex(x => x.OrganizationId);
        builder.HasIndex(x => x.HotelId);
        builder.HasIndex(x => x.EventSpaceId);
        builder.HasIndex(x => x.OrganizerId);
        builder.HasIndex(x => x.Type);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.StartDateTime);
        builder.HasIndex(x => x.EndDateTime);
        builder.HasIndex(x => new { x.StartDateTime, x.EndDateTime });
        builder.HasIndex(x => new { x.EventSpaceId, x.StartDateTime, x.EndDateTime });

        // Relationships
        builder.HasOne(x => x.Hotel)
            .WithMany()
            .HasForeignKey(x => x.HotelId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(x => x.EventSpace)
            .WithMany(x => x.Events)
            .HasForeignKey(x => x.EventSpaceId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(x => x.Organizer)
            .WithMany()
            .HasForeignKey(x => x.OrganizerId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(x => x.EventServices)
            .WithOne(x => x.Event)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(x => x.Attendees)
            .WithOne(x => x.Event)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(x => x.Equipment)
            .WithOne(x => x.Event)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(x => x.Payments)
            .WithOne(x => x.Event)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        // Tenant isolation and soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

/// <summary>
/// Entity configuration for EventSpace
/// </summary>
public class EventSpaceConfiguration : IEntityTypeConfiguration<EventSpace>
{
    public void Configure(EntityTypeBuilder<EventSpace> builder)
    {
        builder.ToTable("EventSpaces", "Events");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Description)
            .HasMaxLength(1000);
            
        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(50);
            
        builder.Property(x => x.AvailableEquipment)
            .HasMaxLength(2000);
            
        builder.Property(x => x.HourlyRate)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.DailyRate)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.WeeklyRate)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.CleaningFee)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.SecurityDeposit)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.AreaSquareMeters)
            .HasColumnType("decimal(10,2)");
            
        builder.Property(x => x.CeilingHeight)
            .HasColumnType("decimal(6,2)");
            
        builder.Property(x => x.Location)
            .HasMaxLength(100);
            
        builder.Property(x => x.AccessInstructions)
            .HasMaxLength(1000);
            
        builder.Property(x => x.SetupRequirements)
            .HasMaxLength(1000);
            
        builder.Property(x => x.SafetyInstructions)
            .HasMaxLength(1000);
            
        builder.Property(x => x.LayoutOptions)
            .HasMaxLength(2000);
            
        builder.Property(x => x.Images)
            .HasMaxLength(2000);

        // Indexes
        builder.HasIndex(x => x.OrganizationId);
        builder.HasIndex(x => x.HotelId);
        builder.HasIndex(x => x.Name);
        builder.HasIndex(x => x.Type);
        builder.HasIndex(x => x.IsActive);
        builder.HasIndex(x => x.MaxCapacity);
        builder.HasIndex(x => x.ComfortableCapacity);

        // Relationships
        builder.HasOne(x => x.Hotel)
            .WithMany()
            .HasForeignKey(x => x.HotelId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(x => x.Events)
            .WithOne(x => x.EventSpace)
            .HasForeignKey(x => x.EventSpaceId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(x => x.Equipment)
            .WithOne(x => x.EventSpace)
            .HasForeignKey(x => x.EventSpaceId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(x => x.UnavailablePeriods)
            .WithOne(x => x.EventSpace)
            .HasForeignKey(x => x.EventSpaceId)
            .OnDelete(DeleteBehavior.Cascade);

        // Tenant isolation and soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

/// <summary>
/// Entity configuration for EventAttendee
/// </summary>
public class EventAttendeeConfiguration : IEntityTypeConfiguration<EventAttendee>
{
    public void Configure(EntityTypeBuilder<EventAttendee> builder)
    {
        builder.ToTable("EventAttendees", "Events");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(20);
            
        builder.Property(x => x.Company)
            .HasMaxLength(100);
            
        builder.Property(x => x.Position)
            .HasMaxLength(100);
            
        builder.Property(x => x.Title)
            .HasMaxLength(50);
            
        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
            
        builder.Property(x => x.DietaryRestrictions)
            .HasMaxLength(500);
            
        builder.Property(x => x.SpecialNeeds)
            .HasMaxLength(500);
            
        builder.Property(x => x.BadgeName)
            .HasMaxLength(100);
            
        builder.Property(x => x.BadgeTitle)
            .HasMaxLength(100);
            
        builder.Property(x => x.AccommodationRequests)
            .HasMaxLength(1000);
            
        builder.Property(x => x.SessionsAttending)
            .HasMaxLength(1000);
            
        builder.Property(x => x.Notes)
            .HasMaxLength(1000);
            
        builder.Property(x => x.RegistrationSource)
            .HasMaxLength(100);
            
        builder.Property(x => x.RegistrationFee)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.PaymentReference)
            .HasMaxLength(100);
            
        builder.Property(x => x.QrCode)
            .HasMaxLength(200);
            
        builder.Property(x => x.EmergencyContactName)
            .HasMaxLength(100);
            
        builder.Property(x => x.EmergencyContactPhone)
            .HasMaxLength(20);

        // Indexes
        builder.HasIndex(x => x.EventId);
        builder.HasIndex(x => x.Email);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.QrCode);
        builder.HasIndex(x => new { x.EventId, x.Email }).IsUnique();

        // Relationships
        builder.HasOne(x => x.Event)
            .WithMany(x => x.Attendees)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

/// <summary>
/// Entity configuration for EventService
/// </summary>
public class EventServiceConfiguration : IEntityTypeConfiguration<EventService>
{
    public void Configure(EntityTypeBuilder<EventService> builder)
    {
        builder.ToTable("EventServices", "Events");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.ServiceName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Description)
            .HasMaxLength(500);
            
        builder.Property(x => x.UnitPrice)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.TotalPrice)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.SetupCost)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.TeardownCost)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.Category)
            .HasConversion<string>()
            .HasMaxLength(50);
            
        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
            
        builder.Property(x => x.ProviderName)
            .HasMaxLength(100);
            
        builder.Property(x => x.ProviderContact)
            .HasMaxLength(255);
            
        builder.Property(x => x.Requirements)
            .HasMaxLength(1000);
            
        builder.Property(x => x.Notes)
            .HasMaxLength(1000);
            
        builder.Property(x => x.CancellationReason)
            .HasMaxLength(500);
            
        builder.Property(x => x.PaymentReference)
            .HasMaxLength(100);

        // Indexes
        builder.HasIndex(x => x.EventId);
        builder.HasIndex(x => x.Category);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.ServiceDate);

        // Relationships
        builder.HasOne(x => x.Event)
            .WithMany(x => x.EventServices)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

/// <summary>
/// Entity configuration for EventEquipment
/// </summary>
public class EventEquipmentConfiguration : IEntityTypeConfiguration<EventEquipment>
{
    public void Configure(EntityTypeBuilder<EventEquipment> builder)
    {
        builder.ToTable("EventEquipment", "Events");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.EquipmentName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Description)
            .HasMaxLength(500);
            
        builder.Property(x => x.RentalCost)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
            
        builder.Property(x => x.Condition)
            .HasMaxLength(500);
            
        builder.Property(x => x.Notes)
            .HasMaxLength(1000);
            
        builder.Property(x => x.TechnicianNotes)
            .HasMaxLength(1000);

        // Indexes
        builder.HasIndex(x => x.EventId);
        builder.HasIndex(x => x.EventSpaceEquipmentId);
        builder.HasIndex(x => x.Status);

        // Relationships
        builder.HasOne(x => x.Event)
            .WithMany(x => x.Equipment)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(x => x.Equipment)
            .WithMany(x => x.EventEquipments)
            .HasForeignKey(x => x.EventSpaceEquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

/// <summary>
/// Entity configuration for EventPayment
/// </summary>
public class EventPaymentConfiguration : IEntityTypeConfiguration<EventPayment>
{
    public void Configure(EntityTypeBuilder<EventPayment> builder)
    {
        builder.ToTable("EventPayments", "Events");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Amount)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.PaymentMethod)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.Reference)
            .HasMaxLength(100);
            
        builder.Property(x => x.TransactionId)
            .HasMaxLength(100);
            
        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
            
        builder.Property(x => x.Notes)
            .HasMaxLength(500);
            
        builder.Property(x => x.ProcessedBy)
            .HasMaxLength(100);

        // Indexes
        builder.HasIndex(x => x.EventId);
        builder.HasIndex(x => x.Reference);
        builder.HasIndex(x => x.TransactionId);
        builder.HasIndex(x => x.PaymentDate);
        builder.HasIndex(x => x.Status);

        // Relationships
        builder.HasOne(x => x.Event)
            .WithMany(x => x.Payments)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(x => x.RefundForPayment)
            .WithMany()
            .HasForeignKey(x => x.RefundForPaymentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

/// <summary>
/// Entity configuration for EventSpaceEquipment
/// </summary>
public class EventSpaceEquipmentConfiguration : IEntityTypeConfiguration<EventSpaceEquipment>
{
    public void Configure(EntityTypeBuilder<EventSpaceEquipment> builder)
    {
        builder.ToTable("EventSpaceEquipment", "Events");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Description)
            .HasMaxLength(500);
            
        builder.Property(x => x.Category)
            .HasMaxLength(50);
            
        builder.Property(x => x.DailyRentalRate)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.HourlyRentalRate)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.SetupInstructions)
            .HasMaxLength(1000);
            
        builder.Property(x => x.Specifications)
            .HasMaxLength(1000);
            
        builder.Property(x => x.MaintenanceNotes)
            .HasMaxLength(1000);

        // Indexes
        builder.HasIndex(x => x.EventSpaceId);
        builder.HasIndex(x => x.Category);
        builder.HasIndex(x => x.IsActive);

        // Relationships
        builder.HasOne(x => x.EventSpace)
            .WithMany(x => x.Equipment)
            .HasForeignKey(x => x.EventSpaceId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(x => x.EventEquipments)
            .WithOne(x => x.Equipment)
            .HasForeignKey(x => x.EventSpaceEquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

/// <summary>
/// Entity configuration for EventSpaceUnavailability
/// </summary>
public class EventSpaceUnavailabilityConfiguration : IEntityTypeConfiguration<EventSpaceUnavailability>
{
    public void Configure(EntityTypeBuilder<EventSpaceUnavailability> builder)
    {
        builder.ToTable("EventSpaceUnavailability", "Events");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Reason)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(50);
            
        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        // Indexes
        builder.HasIndex(x => x.EventSpaceId);
        builder.HasIndex(x => x.StartDateTime);
        builder.HasIndex(x => x.EndDateTime);
        builder.HasIndex(x => new { x.StartDateTime, x.EndDateTime });
        builder.HasIndex(x => x.Type);
        builder.HasIndex(x => x.IsActive);

        // Relationships
        builder.HasOne(x => x.EventSpace)
            .WithMany(x => x.UnavailablePeriods)
            .HasForeignKey(x => x.EventSpaceId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}