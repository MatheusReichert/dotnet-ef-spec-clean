namespace MyApp.Domain.Events;

public record ProductCreatedEvent(Guid ProductId, string Name, decimal Price) : IDomainEvent;

public record ProductUpdatedEvent(Guid ProductId, string Name, decimal OldPrice, decimal NewPrice) : IDomainEvent;

public record ProductStockAddedEvent(Guid ProductId, int Quantity, int NewTotal) : IDomainEvent;

public record ProductStockDepletedEvent(Guid ProductId, int QuantityRemoved, int Remaining) : IDomainEvent;

public record ProductDiscountAppliedEvent(Guid ProductId, decimal OriginalPrice, decimal DiscountedPrice, decimal Percentual) : IDomainEvent;
