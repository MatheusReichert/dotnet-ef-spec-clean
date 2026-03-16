using MyApp.Domain.Events;
using MyApp.Domain.Exceptions;
using MyApp.Domain.ValueObjects;

namespace MyApp.Domain.Entities;

public class Product : IHasDomainEvents
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public Guid Id { get; private set; }
    public ProductName Name { get; private set; } = null!;
    public string Description { get; private set; } = string.Empty;
    public Money Price { get; private set; } = null!;
    public int Stock { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private Product() { }

    public static Product Create(string name, string description, decimal price, int stock, string currency = "BRL")
    {
        if (stock < 0)
            throw new DomainException("Initial stock cannot be negative.");
        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("Description is required.");

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = ProductName.Of(name),
            Description = description.Trim(),
            Price = Money.Of(price, currency),
            Stock = stock,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        product.Raise(new ProductCreatedEvent(product.Id, product.Name.Value, product.Price.Amount));
        return product;
    }

    public void Update(string name, string description, decimal price, string currency = "BRL")
    {
        EnsureActive();

        var oldPrice = Price.Amount;

        Name = ProductName.Of(name);
        Description = description.Trim();
        Price = Money.Of(price, currency);
        UpdatedAt = DateTime.UtcNow;

        Raise(new ProductUpdatedEvent(Id, Name.Value, oldPrice, Price.Amount));
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity to add must be greater than zero.");

        Stock += quantity;
        UpdatedAt = DateTime.UtcNow;

        Raise(new ProductStockAddedEvent(Id, quantity, Stock));
    }

    public void RemoveStock(int quantity)
    {
        EnsureActive();

        if (quantity <= 0)
            throw new DomainException("Quantity to remove must be greater than zero.");
        if (quantity > Stock)
            throw new DomainException($"Insufficient stock. Available: {Stock}, Requested: {quantity}.");

        Stock -= quantity;
        UpdatedAt = DateTime.UtcNow;

        Raise(new ProductStockDepletedEvent(Id, quantity, Stock));
    }

    public void ApplyDiscount(decimal percentual)
    {
        EnsureActive();

        var original = Price.Amount;
        Price = Price.ApplyDiscount(percentual);
        UpdatedAt = DateTime.UtcNow;

        Raise(new ProductDiscountAppliedEvent(Id, original, Price.Amount, percentual));
    }

    public void Deactivate()
    {
        if (!IsActive) return;
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (IsActive) return;
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ClearDomainEvents() => _domainEvents.Clear();

    private void Raise(IDomainEvent @event) => _domainEvents.Add(@event);

    private void EnsureActive()
    {
        if (!IsActive)
            throw new DomainException($"Product '{Name.Value}' is inactive and cannot be modified.");
    }
}
