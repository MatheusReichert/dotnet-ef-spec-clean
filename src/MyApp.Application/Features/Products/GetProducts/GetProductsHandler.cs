using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common;
using MyApp.Application.Common.Models;

namespace MyApp.Application.Features.Products.GetProducts;

public class GetProductsHandler(IAppDbContext db) : IRequestHandler<GetProductsQuery, PagedResult<ProductSummaryDto>>
{
    public async Task<PagedResult<ProductSummaryDto>> Handle(GetProductsQuery query, CancellationToken ct)
    {
        var filterSpec = new ProductFilterSpec(query.Name, query.MinPrice, query.MaxPrice);
        var pagedSpec  = new ProductFilterPagedSpec(query.Name, query.MinPrice, query.MaxPrice, query.Page, query.PageSize);

        var totalCount = await db.Products.WithSpec(filterSpec).CountAsync(ct);

        var items = await db.Products.WithSpec(pagedSpec)
            .Select(p => new ProductSummaryDto(p.Id, p.Name.Value, p.Price.Amount, p.Stock, p.IsActive))
            .ToListAsync(ct);

        return new PagedResult<ProductSummaryDto>(items, totalCount, query.Page, query.PageSize);
    }
}
