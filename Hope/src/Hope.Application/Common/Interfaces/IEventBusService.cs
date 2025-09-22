using Hope.Core.Common;

namespace Hope.Application.Common.Interfaces;

/// <summary>
/// Event bus service interface for publishing and handling events
/// </summary>
public interface IEventBusService
{
    /// <summary>
    /// Publishes a domain event to all registered handlers
    /// </summary>
    Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : IDomainEvent;

    /// <summary>
    /// Publishes multiple domain events
    /// </summary>
    Task PublishAsync(IEnumerable<IDomainEvent> events, CancellationToken cancellationToken = default);

    /// <summary>
    /// Subscribes to a specific event type
    /// </summary>
    void Subscribe<T>(Func<T, CancellationToken, Task> handler) where T : IDomainEvent;

    /// <summary>
    /// Unsubscribes from a specific event type
    /// </summary>
    void Unsubscribe<T>(Func<T, CancellationToken, Task> handler) where T : IDomainEvent;

    /// <summary>
    /// Publishes an integration event to external systems
    /// </summary>
    Task PublishIntegrationEventAsync<T>(T @event, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Gets the count of active subscriptions
    /// </summary>
    int GetSubscriptionCount();

    /// <summary>
    /// Gets event processing statistics
    /// </summary>
    EventBusStatistics GetStatistics();
}

/// <summary>
/// Supporting class for event bus statistics
/// </summary>
public class EventBusStatistics
{
    public int TotalEventsPublished { get; set; }
    public int TotalEventsProcessed { get; set; }
    public int FailedEvents { get; set; }
    public int ActiveSubscriptions { get; set; }
    public TimeSpan AverageProcessingTime { get; set; }
    public DateTime LastEventAt { get; set; }
}