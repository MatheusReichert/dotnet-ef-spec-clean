using MediatR;
using MyApp.Application.Common.Models;

namespace MyApp.Application.Features.Products.GetProducts;

public record GetProductsQuery(
    string? Name = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int Page = 1,
    int PageSize = 10) : IRequest<PagedResult<ProductSummaryDto>>;

public record ProductSummaryDto(Guid Id, string Name, decimal Price, int Stock, bool IsActive);
