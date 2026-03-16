using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common;
using MyApp.Application.Features.Products.Shared;

namespace MyApp.Application.Features.Products.AdjustStock;

public class AdjustStockHandler(IAppDbContext db) : IRequestHandler<AdjustStockCommand>
{
    public async Task Handle(AdjustStockCommand cmd, CancellationToken ct)
    {
        var spec = new ProductByIdSpec(cmd.ProductId);
        var product = await db.Products.WithSpec(spec).FirstOrDefaultAsync(ct)
            ?? throw new KeyNotFoundException($"Product {cmd.ProductId} not found.");

        if (cmd.Operation == StockOperation.Add)
            product.AddStock(cmd.Quantity);
        else
            product.RemoveStock(cmd.Quantity);

        await db.SaveChangesAsync(ct);
    }
}
