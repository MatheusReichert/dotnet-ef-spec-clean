using MediatR;
using MyApp.Application.Common;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Products.CreateProduct;

public class CreateProductHandler(IAppDbContext db) : IRequestHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(CreateProductCommand cmd, CancellationToken ct)
    {
        var product = Product.Create(cmd.Name, cmd.Description, cmd.Price, cmd.Stock);
        db.Products.Add(product);
        await db.SaveChangesAsync(ct);
        return product.Id;
    }
}
