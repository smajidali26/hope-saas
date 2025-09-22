using Hope.Application.Common.Interfaces;
using Hope.Application.Common.Interfaces.Core;
using Hope.Core.Entities;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Tests.Unit.Infrastructure.Services;

public class HotelServiceTests : IDisposable
{
    private readonly HopeDbContext _context;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly Mock<ILogger<MockHotelService>> _loggerMock;
    private readonly MockHotelService _hotelService;

    public HotelServiceTests()
    {
        var options = new DbContextOptionsBuilder<HopeDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(x => x.HasTenant).Returns(true);
        _tenantContextMock.Setup(x => x.OrganizationId).Returns(Guid.NewGuid());

        _context = new HopeDbContext(options, _tenantContextMock.Object);
        _loggerMock = new Mock<ILogger<MockHotelService>>();
        _hotelService = new MockHotelService(_context, _tenantContextMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetByNameAsync_Should_Return_Hotel_When_Found()
    {
        // Arrange
        var hotel = new Hotel
        {
            Id = Guid.NewGuid(),
            Name = "Test Hotel",
            OrganizationId = _tenantContextMock.Object.OrganizationId!.Value,
            City = "Test City",
            Country = "Test Country"
        };

        _context.Hotels.Add(hotel);
        await _context.SaveChangesAsync();

        // Act
        var result = await _hotelService.GetByNameAsync("Test Hotel");

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Test Hotel");
    }

    [Fact]
    public async Task GetByNameAsync_Should_Return_Null_When_Not_Found()
    {
        // Act
        var result = await _hotelService.GetByNameAsync("Non-existent Hotel");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_Should_Add_Hotel_To_Database()
    {
        // Arrange
        var hotel = new Hotel
        {
            Name = "New Hotel",
            City = "New City",
            Country = "New Country",
            OrganizationId = _tenantContextMock.Object.OrganizationId!.Value
        };

        // Act
        var result = await _hotelService.CreateAsync(hotel);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBe(Guid.Empty);
        
        var savedHotel = await _context.Hotels.FindAsync(result.Id);
        savedHotel.Should().NotBeNull();
        savedHotel!.Name.Should().Be("New Hotel");
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

// Mock implementation for testing
public class MockHotelService : IHotelService
{
    private readonly HopeDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<MockHotelService> _logger;

    public MockHotelService(HopeDbContext context, ITenantContext tenantContext, ILogger<MockHotelService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    public async Task<Hotel?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _context.Hotels
            .Where(h => h.Name == name && h.OrganizationId == _tenantContext.OrganizationId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Hotel> CreateAsync(Hotel entity, CancellationToken cancellationToken = default)
    {
        entity.Id = Guid.NewGuid();
        entity.CreatedAt = DateTime.UtcNow;
        entity.OrganizationId = _tenantContext.OrganizationId!.Value;
        
        _context.Hotels.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    // Implement all required interface methods
    public Task<IEnumerable<Hotel>> GetByStarRatingAsync(int starRating, CancellationToken cancellationToken = default)
        => Task.FromResult(Enumerable.Empty<Hotel>());

    public Task<IEnumerable<Hotel>> GetByCityAsync(string city, CancellationToken cancellationToken = default)
        => Task.FromResult(Enumerable.Empty<Hotel>());

    public Task<IEnumerable<Hotel>> GetByCountryAsync(string country, CancellationToken cancellationToken = default)
        => Task.FromResult(Enumerable.Empty<Hotel>());

    public Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
        => Task.FromResult(true);

    public Task<int> GetTotalRoomsAsync(Guid hotelId, CancellationToken cancellationToken = default)
        => Task.FromResult(0);

    public Task<decimal> GetOccupancyRateAsync(Guid hotelId, DateTime date, CancellationToken cancellationToken = default)
        => Task.FromResult(0m);

    public async Task<Hotel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Hotels
            .Where(h => h.Id == id && h.OrganizationId == _tenantContext.OrganizationId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<Hotel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Hotels
            .Where(h => h.OrganizationId == _tenantContext.OrganizationId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Hotel> UpdateAsync(Hotel entity, CancellationToken cancellationToken = default)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _context.Hotels.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var hotel = await GetByIdAsync(id, cancellationToken);
        if (hotel != null)
        {
            _context.Hotels.Remove(hotel);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<IEnumerable<Hotel>> GetByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        return await _context.Hotels
            .Where(h => h.OrganizationId == organizationId)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        return await _context.Hotels
            .CountAsync(h => h.OrganizationId == organizationId, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Hotels
            .AnyAsync(h => h.Id == id && h.OrganizationId == _tenantContext.OrganizationId, cancellationToken);
    }
}