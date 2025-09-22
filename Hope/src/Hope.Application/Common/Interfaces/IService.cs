using Hope.Core.Common;

namespace Hope.Application.Common.Interfaces;

/// <summary>
/// Generic service interface for aggregate root entities with domain event handling
/// </summary>
/// <typeparam name="T">Entity type that implements IAggregateRoot</typeparam>
public interface IService<T> : IEntityService<T> where T : AuditableEntity, IAggregateRoot
{
    // Inherits all methods from IEntityService<T>
    // Additional methods specific to aggregate roots can be added here
}