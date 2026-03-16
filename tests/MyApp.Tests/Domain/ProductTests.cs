using MyApp.Domain.Entities;
using MyApp.Domain.Events;
using MyApp.Domain.Exceptions;

namespace MyApp.Tests.Domain;

public class ProductTests
{
    private static Product NewProduct(int stock = 10) =>
        Product.Create("Monitor", "Full HD 24''", 999.99m, stock);

    // --- Create ---

    [Fact]
    public void Create_ValidParams_ReturnsActiveProduct()
    {
        var product = NewProduct();

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("Monitor", product.Name.Value);
        Assert.Equal(999.99m, product.Price.Amount);
        Assert.Equal(10, product.Stock);
        Assert.True(product.IsActive);
    }

    [Fact]
    public void Create_RaisesProductCreatedEvent()
    {
        var product = NewProduct();

        Assert.Single(product.DomainEvents);
        Assert.IsType<ProductCreatedEvent>(product.DomainEvents[0]);
    }

    [Fact]
    public void Create_NegativeStock_Throws()
    {
        Assert.Throws<DomainException>(() => Product.Create("X", "desc", 10m, -1));
    }

    [Fact]
    public void Create_EmptyDescription_Throws()
    {
        Assert.Throws<DomainException>(() => Product.Create("X", "", 10m, 0));
    }

    // --- Update ---

    [Fact]
    public void Update_ValidParams_UpdatesFields()
    {
        var product = NewProduct();
        product.ClearDomainEvents();

        product.Update("Monitor 4K", "Ultra HD", 1499m);

        Assert.Equal("Monitor 4K", product.Name.Value);
        Assert.Equal(1499m, product.Price.Amount);
        Assert.NotNull(product.UpdatedAt);
    }

    [Fact]
    public void Update_InactiveProduct_Throws()
    {
        var product = NewProduct();
        product.Deactivate();

        Assert.Throws<DomainException>(() => product.Update("X", "desc", 10m));
    }

    // --- AddStock ---

    [Fact]
    public void AddStock_ValidQuantity_IncreasesStock()
    {
        var product = NewProduct(stock: 5);
        product.ClearDomainEvents();

        product.AddStock(3);

        Assert.Equal(8, product.Stock);
        Assert.Single(product.DomainEvents);
        Assert.IsType<ProductStockAddedEvent>(product.DomainEvents[0]);
    }

    [Fact]
    public void AddStock_ZeroQuantity_Throws()
    {
        var product = NewProduct();

        Assert.Throws<DomainException>(() => product.AddStock(0));
    }

    [Fact]
    public void AddStock_NegativeQuantity_Throws()
    {
        var product = NewProduct();

        Assert.Throws<DomainException>(() => product.AddStock(-5));
    }

    // --- RemoveStock ---

    [Fact]
    public void RemoveStock_ValidQuantity_DecreasesStock()
    {
        var product = NewProduct(stock: 10);
        product.ClearDomainEvents();

        product.RemoveStock(4);

        Assert.Equal(6, product.Stock);
    }

    [Fact]
    public void RemoveStock_InsufficientStock_Throws()
    {
        var product = NewProduct(stock: 3);

        Assert.Throws<DomainException>(() => product.RemoveStock(5));
    }

    [Fact]
    public void RemoveStock_InactiveProduct_Throws()
    {
        var product = NewProduct();
        product.Deactivate();

        Assert.Throws<DomainException>(() => product.RemoveStock(1));
    }

    [Fact]
    public void RemoveStock_ExactlyAvailable_ReducesToZero()
    {
        var product = NewProduct(stock: 5);
        product.ClearDomainEvents();

        product.RemoveStock(5);

        Assert.Equal(0, product.Stock);
    }

    // --- ApplyDiscount ---

    [Fact]
    public void ApplyDiscount_ValidPercentual_ReducesPrice()
    {
        var product = Product.Create("X", "desc", 200m, 1);
        product.ClearDomainEvents();

        product.ApplyDiscount(25m);

        Assert.Equal(150m, product.Price.Amount);
    }

    [Fact]
    public void ApplyDiscount_InactiveProduct_Throws()
    {
        var product = NewProduct();
        product.Deactivate();

        Assert.Throws<DomainException>(() => product.ApplyDiscount(10m));
    }

    // --- Activate / Deactivate ---

    [Fact]
    public void Deactivate_ActiveProduct_BecomesInactive()
    {
        var product = NewProduct();

        product.Deactivate();

        Assert.False(product.IsActive);
    }

    [Fact]
    public void Deactivate_AlreadyInactive_NoOp()
    {
        var product = NewProduct();
        product.Deactivate();
        product.ClearDomainEvents();
        var updatedAtBefore = product.UpdatedAt;

        product.Deactivate(); // second call should be no-op

        Assert.Equal(updatedAtBefore, product.UpdatedAt);
    }

    [Fact]
    public void Activate_InactiveProduct_BecomesActive()
    {
        var product = NewProduct();
        product.Deactivate();

        product.Activate();

        Assert.True(product.IsActive);
    }

    // --- ClearDomainEvents ---

    [Fact]
    public void ClearDomainEvents_RemovesAll()
    {
        var product = NewProduct();
        Assert.NotEmpty(product.DomainEvents);

        product.ClearDomainEvents();

        Assert.Empty(product.DomainEvents);
    }
}
