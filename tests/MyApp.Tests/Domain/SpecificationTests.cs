using MyApp.Domain.Entities;
using MyApp.Domain.Specifications;
using MyApp.Application.Features.Products.Shared;

namespace MyApp.Tests.Domain;

public class SpecificationTests
{
    private static List<Product> SampleProducts() =>
    [
        Product.Create("Active In Stock",    "desc", 50m,  10),
        Product.Create("Active Out Stock",   "desc", 50m,   0),
        Product.Create("Inactive In Stock",  "desc", 50m,  10),
        Product.Create("Active Cheap",       "desc", 10m,   5),
        Product.Create("Active Expensive",   "desc", 500m,  2),
    ];

    private static void Deactivate(List<Product> products, string nameContains)
    {
        foreach (var p in products.Where(p => p.Name.Value.Contains(nameContains)))
            p.Deactivate();
    }

    [Fact]
    public void ActiveProductSpec_FiltersOnlyActive()
    {
        var products = SampleProducts();
        Deactivate(products, "Inactive");
        var spec = new ActiveProductSpec();

        var result = products.Where(spec.Criteria!.Compile()).ToList();

        Assert.All(result, p => Assert.True(p.IsActive));
        Assert.Equal(4, result.Count);
    }

    [Fact]
    public void InStockSpec_FiltersOnlyWithStock()
    {
        var products = SampleProducts();
        var spec = new InStockSpec();

        var result = products.Where(spec.Criteria!.Compile()).ToList();

        Assert.All(result, p => Assert.True(p.Stock > 0));
        Assert.DoesNotContain(result, p => p.Name.Value.Contains("Out Stock"));
    }

    [Fact]
    public void InPriceRangeSpec_FiltersCorrectRange()
    {
        var products = SampleProducts();
        var spec = new InPriceRangeSpec(20m, 100m);

        var result = products.Where(spec.Criteria!.Compile()).ToList();

        Assert.All(result, p => Assert.InRange(p.Price.Amount, 20m, 100m));
    }

    [Fact]
    public void And_Composer_CombinesWithBothMustMatch()
    {
        var products = SampleProducts();
        Deactivate(products, "Inactive");

        var active = new ActiveProductSpec();
        var inStock = new InStockSpec();
        var composed = active.And(inStock);

        var result = products.Where(composed.Criteria!.Compile()).ToList();

        Assert.All(result, p =>
        {
            Assert.True(p.IsActive);
            Assert.True(p.Stock > 0);
        });
    }

    [Fact]
    public void Or_Composer_ReturnsMatchingEither()
    {
        var products = SampleProducts();
        Deactivate(products, "Inactive");

        var cheap = new InPriceRangeSpec(0m, 15m);    // only "Active Cheap"
        var expensive = new InPriceRangeSpec(400m, 600m); // only "Active Expensive"
        var composed = cheap.Or(expensive);

        var result = products.Where(composed.Criteria!.Compile()).ToList();

        Assert.Equal(2, result.Count);
        Assert.Contains(result, p => p.Name.Value == "Active Cheap");
        Assert.Contains(result, p => p.Name.Value == "Active Expensive");
    }

    [Fact]
    public void Not_Composer_InvertsSpec()
    {
        var products = SampleProducts();
        Deactivate(products, "Inactive");

        var notActive = new ActiveProductSpec().Not();

        var result = products.Where(notActive.Criteria!.Compile()).ToList();

        Assert.All(result, p => Assert.False(p.IsActive));
    }

    [Fact]
    public void AvailableForOperationSpec_RequiresActiveAndInStock()
    {
        var products = SampleProducts();
        Deactivate(products, "Inactive");

        var spec = new AvailableForOperationSpec();

        var result = products.Where(spec.Criteria!.Compile()).ToList();

        Assert.All(result, p =>
        {
            Assert.True(p.IsActive);
            Assert.True(p.Stock > 0);
        });
        Assert.DoesNotContain(result, p => p.Name.Value.Contains("Out Stock"));
        Assert.DoesNotContain(result, p => p.Name.Value.Contains("Inactive"));
    }
}
