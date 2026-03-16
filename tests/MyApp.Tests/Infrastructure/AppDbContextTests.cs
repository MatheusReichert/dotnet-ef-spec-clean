using MyApp.Domain.Entities;
using MyApp.Tests.Helpers;

namespace MyApp.Tests.Infrastructure;

public class AppDbContextTests
{
    [Fact]
    public async Task SaveChangesAsync_ClearsDomainEventsFromEntities()
    {
        await using var db = TestDbContextFactory.Create();
        var product = Product.Create("Widget", "desc", 10m, 1);
        db.Products.Add(product);

        Assert.NotEmpty(product.DomainEvents); // evento levantado antes do save

        await db.SaveChangesAsync(TestContext.Current.CancellationToken);

        Assert.Empty(product.DomainEvents); // AppDbContext.CollectAndClearEvents() limpou
    }

    [Fact]
    public async Task SaveChangesAsync_MultipleEntities_ClearsAllDomainEvents()
    {
        await using var db = TestDbContextFactory.Create();
        var p1 = Product.Create("A", "desc", 10m, 1);
        var p2 = Product.Create("B", "desc", 20m, 2);
        db.Products.Add(p1);
        db.Products.Add(p2);

        await db.SaveChangesAsync(TestContext.Current.CancellationToken);

        Assert.Empty(p1.DomainEvents);
        Assert.Empty(p2.DomainEvents);
    }
}
