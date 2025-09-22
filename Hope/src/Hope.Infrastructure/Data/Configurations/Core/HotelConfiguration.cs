using Hope.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Core;

/// <summary>
/// Entity configuration for Hotel
/// </summary>
public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.ToTable("Hotel", "Core");

        builder.HasKey(x => x.Id);
        
        // Required properties
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(500);
            
        builder.Property(x => x.City)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Country)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.PostalCode)
            .IsRequired()
            .HasMaxLength(20);
            
        builder.Property(x => x.Phone)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(320);
            
        builder.Property(x => x.Currency)
            .IsRequired()
            .HasMaxLength(3)
            .HasDefaultValue("USD");
            
        builder.Property(x => x.TimeZone)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("UTC");
            
        builder.Property(x => x.Language)
            .IsRequired()
            .HasMaxLength(10)
            .HasDefaultValue("en-US");
            
        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // Optional properties
        builder.Property(x => x.Description)
            .HasMaxLength(1000);
            
        builder.Property(x => x.State)
            .HasMaxLength(100);
            
        builder.Property(x => x.Website)
            .HasMaxLength(500);
            
        builder.Property(x => x.Amenities)
            .HasColumnType("nvarchar(max)");
            
        builder.Property(x => x.Policies)
            .HasColumnType("nvarchar(max)");
            
        builder.Property(x => x.Settings)
            .HasColumnType("nvarchar(max)");

        // Time properties with defaults
        builder.Property(x => x.CheckInTime)
            .IsRequired()
            .HasColumnType("time")
            .HasDefaultValue(new TimeSpan(15, 0, 0)); // 15:00:00
            
        builder.Property(x => x.CheckOutTime)
            .IsRequired()
            .HasColumnType("time")
            .HasDefaultValue(new TimeSpan(11, 0, 0)); // 11:00:00

        // Indexes matching database schema
        builder.HasIndex(x => x.OrganizationId)
            .HasDatabaseName("IX_Hotel_OrganizationId");
            
        builder.HasIndex(x => x.IsActive)
            .HasDatabaseName("IX_Hotel_IsActive");
            
        builder.HasIndex(x => x.City)
            .HasDatabaseName("IX_Hotel_City");
            
        builder.HasIndex(x => x.Country)
            .HasDatabaseName("IX_Hotel_Country");
            
        builder.HasIndex(x => x.StarRating)
            .HasDatabaseName("IX_Hotel_StarRating");

        // Composite index
        builder.HasIndex(x => new { x.OrganizationId, x.IsActive })
            .HasDatabaseName("IX_Hotel_OrganizationId_IsActive")
            .HasFilter("[IsDeleted] = 0");

        // Relationships
        builder.HasMany(x => x.Rooms)
            .WithOne(x => x.Hotel)
            .HasForeignKey(x => x.HotelId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(x => x.Staff)
            .WithOne(x => x.Hotel)
            .HasForeignKey(x => x.HotelId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(x => x.Services)
            .WithOne(x => x.Hotel)
            .HasForeignKey(x => x.HotelId)
            .OnDelete(DeleteBehavior.Restrict);

        // Tenant isolation and soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}