using MyApp.Application.Common;
using MyApp.Application.Features.Products.GetProducts;
using MyApp.Domain.Entities;
using MyApp.Tests.Helpers;
using NSubstitute;

namespace MyApp.Tests.Application;

public class GetProductsHandlerTests
{
    private static Product[] SampleProducts() =>
    [
        Product.Create("Apple",  "Fruit",  5m,  10),
        Product.Create("Banana", "Fruit",  3m,  20),
        Product.Create("Cherry", "Fruit", 12m,   5),
        Product.Create("Durian", "Fruit", 50m,   2),
    ];

    private static GetProductsHandler HandlerWith(params Product[] products)
    {
        var db = Substitute.For<IAppDbContext>();
        var dbSet = DbSetSubstitute.Of(products);  // criado antes do Returns
        db.Products.Returns(dbSet);
        return new GetProductsHandler(db);
    }

    [Fact]
    public async Task Handle_NoFilter_ReturnsAllProducts()
    {
        var handler = HandlerWith(SampleProducts());

        var result = await handler.Handle(new GetProductsQuery(), CancellationToken.None);

        Assert.Equal(4, result.TotalCount);
        Assert.Equal(4, result.Items.Count);
    }

    [Fact]
    public async Task Handle_NameFilter_ReturnsMatchingProducts()
    {
        var handler = HandlerWith(SampleProducts());

        var result = await handler.Handle(new GetProductsQuery(Name: "Ban"), CancellationToken.None);

        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Banana", result.Items[0].Name);
    }

    [Fact]
    public async Task Handle_PriceRangeFilter_ReturnsInRange()
    {
        var handler = HandlerWith(SampleProducts());

        var result = await handler.Handle(new GetProductsQuery(MinPrice: 4m, MaxPrice: 15m), CancellationToken.None);

        Assert.Equal(2, result.TotalCount); // Apple (5) e Cherry (12)
        Assert.All(result.Items, item => Assert.InRange(item.Price, 4m, 15m));
    }

    [Fact]
    public async Task Handle_Pagination_ReturnsCorrectPage()
    {
        var handler = HandlerWith(SampleProducts());

        var page1 = await handler.Handle(new GetProductsQuery(Page: 1, PageSize: 2), CancellationToken.None);
        var page2 = await handler.Handle(new GetProductsQuery(Page: 2, PageSize: 2), CancellationToken.None);

        Assert.Equal(4, page1.TotalCount);
        Assert.Equal(2, page1.Items.Count);
        Assert.Equal(2, page2.Items.Count);
        Assert.Empty(page1.Items.Select(x => x.Id).Intersect(page2.Items.Select(x => x.Id)));
    }

    [Fact]
    public async Task Handle_ResultsOrderedByName()
    {
        var handler = HandlerWith(SampleProducts());

        var result = await handler.Handle(new GetProductsQuery(), CancellationToken.None);

        var names = result.Items.Select(x => x.Name).ToList();
        Assert.Equal(names.OrderBy(n => n).ToList(), names);
    }
}
