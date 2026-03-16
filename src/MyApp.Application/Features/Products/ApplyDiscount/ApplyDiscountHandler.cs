using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common;
using MyApp.Application.Features.Products.Shared;

namespace MyApp.Application.Features.Products.ApplyDiscount;

public class ApplyDiscountHandler(IAppDbContext db) : IRequestHandler<ApplyDiscountCommand, decimal>
{
    public async Task<decimal> Handle(ApplyDiscountCommand cmd, CancellationToken ct)
    {
        var spec = new ProductByIdSpec(cmd.ProductId);
        var product = await db.Products.WithSpec(spec).FirstOrDefaultAsync(ct)
            ?? throw new KeyNotFoundException($"Product {cmd.ProductId} not found.");

        product.ApplyDiscount(cmd.Percentual);
        await db.SaveChangesAsync(ct);

        return product.Price.Amount;
    }
}
