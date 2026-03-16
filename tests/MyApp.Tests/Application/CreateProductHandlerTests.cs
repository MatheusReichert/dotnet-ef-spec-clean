using MyApp.Application.Common;
using MyApp.Application.Features.Products.CreateProduct;
using MyApp.Domain.Entities;
using MyApp.Tests.Helpers;
using NSubstitute;

namespace MyApp.Tests.Application;

public class CreateProductHandlerTests
{
    private static (IAppDbContext db, CreateProductHandler handler) Setup()
    {
        var db = Substitute.For<IAppDbContext>();
        var products = DbSetSubstitute.Of<Product>();  // criado antes do Returns
        db.Products.Returns(products);
        db.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(1);
        return (db, new CreateProductHandler(db));
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsNewId()
    {
        var (_, handler) = Setup();

        var id = await handler.Handle(
            new CreateProductCommand("Keyboard", "Mechanical", 350m, 20),
            CancellationToken.None);

        Assert.NotEqual(Guid.Empty, id);
    }

    [Fact]
    public async Task Handle_ValidCommand_AddsProductToDbSet()
    {
        var (db, handler) = Setup();

        await handler.Handle(
            new CreateProductCommand("Mouse", "Gaming mouse", 199m, 15),
            CancellationToken.None);

        db.Products.Received(1).Add(Arg.Is<Product>(p =>
            p.Name.Value == "Mouse" &&
            p.Price.Amount == 199m &&
            p.Stock == 15 &&
            p.IsActive));
    }

    [Fact]
    public async Task Handle_ValidCommand_SavesChanges()
    {
        var (db, handler) = Setup();

        await handler.Handle(
            new CreateProductCommand("Headset", "Wireless", 450m, 8),
            CancellationToken.None);

        await db.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
