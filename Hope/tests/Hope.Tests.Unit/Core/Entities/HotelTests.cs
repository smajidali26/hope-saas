using Hope.Core.Entities;
using Hope.Core.Common;

namespace Hope.Tests.Unit.Core.Entities;

public class HotelTests
{
    [Fact]
    public void Hotel_Should_Have_Required_Properties()
    {
        // Arrange
        var hotel = new Hotel();

        // Act & Assert
        hotel.Should().NotBeNull();
        hotel.Id.Should().NotBe(Guid.Empty);
        hotel.Name.Should().NotBeNull();
        hotel.City.Should().NotBeNull();
        hotel.Country.Should().NotBeNull();
    }

    [Fact]
    public void Hotel_Should_Initialize_With_Default_Values()
    {
        // Arrange & Act
        var hotel = new Hotel();

        // Assert
        hotel.StarRating.Should().Be(0);
        hotel.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Hotel_Should_Allow_Setting_Properties()
    {
        // Arrange
        var hotel = new Hotel();
        var name = "Test Hotel";
        var city = "Test City";
        var country = "Test Country";
        var starRating = 5;

        // Act
        hotel.Name = name;
        hotel.City = city;
        hotel.Country = country;
        hotel.StarRating = starRating;

        // Assert
        hotel.Name.Should().Be(name);
        hotel.City.Should().Be(city);
        hotel.Country.Should().Be(country);
        hotel.StarRating.Should().Be(starRating);
    }

    [Fact]
    public void Hotel_Should_Add_Domain_Events()
    {
        // Arrange
        var hotel = new Hotel();
        var domainEvent = new TestDomainEvent();

        // Act
        hotel.AddDomainEvent(domainEvent);

        // Assert
        hotel.DomainEvents.Should().Contain(domainEvent);
    }

    [Fact]
    public void Hotel_Should_Clear_Domain_Events()
    {
        // Arrange
        var hotel = new Hotel();
        var domainEvent = new TestDomainEvent();
        hotel.AddDomainEvent(domainEvent);

        // Act
        hotel.ClearDomainEvents();

        // Assert
        hotel.DomainEvents.Should().BeEmpty();
    }
}

// Test domain event for testing purposes
public class TestDomainEvent : DomainEvent
{
    public string TestProperty { get; set; } = "Test";
}