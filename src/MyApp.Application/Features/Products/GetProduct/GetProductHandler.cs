using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common;

using MyApp.Application.Features.Products.Shared;
namespace MyApp.Application.Features.Products.GetProduct;

public class GetProductHandler(IAppDbContext db) : IRequestHandler<GetProductQuery, ProductDetailDto?>
{
    public async Task<ProductDetailDto?> Handle(GetProductQuery query, CancellationToken ct)
    {
        var spec = new ProductByIdSpec(query.Id);

        return await db.Products.WithSpec(spec)
            .Select(p => new ProductDetailDto(
                p.Id, p.Name.Value, p.Description,
                p.Price.Amount, p.Price.Currency,
                p.Stock, p.IsActive, p.CreatedAt, p.UpdatedAt))
            .FirstOrDefaultAsync(ct);
    }
}
