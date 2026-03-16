using MyApp.Application.Common;
using MyApp.Application.Features.Products.GetProduct;
using MyApp.Domain.Entities;
using MyApp.Tests.Helpers;
using NSubstitute;

namespace MyApp.Tests.Application;

public class GetProductHandlerTests
{
    [Fact]
    public async Task Handle_ExistingId_ReturnsDto()
    {
        var product = Product.Create("Monitor", "4K Display", 1999m, 5);

        var db = Substitute.For<IAppDbContext>();
        var products = DbSetSubstitute.Of(product);
        db.Products.Returns(products);

        var dto = await new GetProductHandler(db)
            .Handle(new GetProductQuery(product.Id), CancellationToken.None);

        Assert.NotNull(dto);
        Assert.Equal(product.Id, dto.Id);
        Assert.Equal("Monitor", dto.Name);
        Assert.Equal("4K Display", dto.Description);
        Assert.Equal(1999m, dto.Price);
        Assert.Equal(5, dto.Stock);
        Assert.True(dto.IsActive);
    }

    [Fact]
    public async Task Handle_NotFoundId_ReturnsNull()
    {
        var db = Substitute.For<IAppDbContext>();
        var products = DbSetSubstitute.Of<Product>();
        db.Products.Returns(products);

        var dto = await new GetProductHandler(db)
            .Handle(new GetProductQuery(Guid.NewGuid()), CancellationToken.None);

        Assert.Null(dto);
    }
}
