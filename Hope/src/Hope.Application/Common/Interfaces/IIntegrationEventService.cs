using Hope.Core.Common.IntegrationEvents;

namespace Hope.Application.Common.Interfaces;

/// <summary>
/// Service for publishing integration events to external systems
/// </summary>
public interface IIntegrationEventService
{
    /// <summary>
    /// Publishes an integration event to external message bus
    /// </summary>
    Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken = default) where T : IntegrationEvent;
    
    /// <summary>
    /// Publishes multiple integration events
    /// </summary>
    Task PublishManyAsync<T>(IEnumerable<T> integrationEvents, CancellationToken cancellationToken = default) where T : IntegrationEvent;
    
    /// <summary>
    /// Publishes integration event with retry policy
    /// </summary>
    Task PublishWithRetryAsync<T>(T integrationEvent, int maxRetries = 3, CancellationToken cancellationToken = default) where T : IntegrationEvent;
}