using MyApp.Domain.Entities;
using MyApp.Domain.Specifications;

namespace MyApp.Application.Features.Products.GetProducts;

public class ProductFilterSpec : Specification<Product>
{
    public ProductFilterSpec(string? name, decimal? minPrice, decimal? maxPrice)
    {
        Where(p =>
            (name == null || p.Name.Value.Contains(name)) &&
            (minPrice == null || p.Price.Amount >= minPrice) &&
            (maxPrice == null || p.Price.Amount <= maxPrice));

        OrderAscending(p => p.Name.Value);
    }
}

public class ProductFilterPagedSpec : ProductFilterSpec
{
    public ProductFilterPagedSpec(string? name, decimal? minPrice, decimal? maxPrice, int page, int pageSize)
        : base(name, minPrice, maxPrice)
    {
        Paginate((page - 1) * pageSize, pageSize);
    }
}
