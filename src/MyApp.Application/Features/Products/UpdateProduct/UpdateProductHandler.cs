using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common;
using MyApp.Application.Features.Products.Shared;

namespace MyApp.Application.Features.Products.UpdateProduct;

public class UpdateProductHandler(IAppDbContext db) : IRequestHandler<UpdateProductCommand>
{
    public async Task Handle(UpdateProductCommand cmd, CancellationToken ct)
    {
        var spec = new ProductByIdSpec(cmd.Id);
        var product = await db.Products.WithSpec(spec).FirstOrDefaultAsync(ct)
            ?? throw new KeyNotFoundException($"Product {cmd.Id} not found.");

        product.Update(cmd.Name, cmd.Description, cmd.Price);
        await db.SaveChangesAsync(ct);
    }
}
