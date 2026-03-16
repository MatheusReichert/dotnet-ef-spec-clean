using MyApp.Application.Common;
using MyApp.Application.Features.Products.AdjustStock;
using MyApp.Domain.Entities;
using MyApp.Domain.Exceptions;
using MyApp.Tests.Helpers;
using NSubstitute;

namespace MyApp.Tests.Application;

public class AdjustStockHandlerTests
{
    private static (Product product, IAppDbContext db, AdjustStockHandler handler) Setup(int stock = 10)
    {
        var product = Product.Create("Widget", "A widget", 99m, stock);
        var db = Substitute.For<IAppDbContext>();
        var dbSet = DbSetSubstitute.Of(product);  // criado antes do Returns
        db.Products.Returns(dbSet);
        db.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(1);
        return (product, db, new AdjustStockHandler(db));
    }

    [Fact]
    public async Task Handle_AddOperation_IncreasesStock()
    {
        var (product, _, handler) = Setup(stock: 10);

        await handler.Handle(new AdjustStockCommand(product.Id, 5, StockOperation.Add), CancellationToken.None);

        Assert.Equal(15, product.Stock);
    }

    [Fact]
    public async Task Handle_RemoveOperation_DecreasesStock()
    {
        var (product, _, handler) = Setup(stock: 10);

        await handler.Handle(new AdjustStockCommand(product.Id, 3, StockOperation.Remove), CancellationToken.None);

        Assert.Equal(7, product.Stock);
    }

    [Fact]
    public async Task Handle_AddOperation_SavesChanges()
    {
        var (product, db, handler) = Setup();

        await handler.Handle(new AdjustStockCommand(product.Id, 1, StockOperation.Add), CancellationToken.None);

        await db.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_RemoveMoreThanAvailable_ThrowsDomainException()
    {
        var (product, _, handler) = Setup(stock: 2);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.Handle(new AdjustStockCommand(product.Id, 5, StockOperation.Remove), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ProductNotFound_ThrowsKeyNotFoundException()
    {
        var db = Substitute.For<IAppDbContext>();
        var emptySet = DbSetSubstitute.Of<Product>();
        db.Products.Returns(emptySet);
        var handler = new AdjustStockHandler(db);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            handler.Handle(new AdjustStockCommand(Guid.NewGuid(), 1, StockOperation.Add), CancellationToken.None));
    }
}
