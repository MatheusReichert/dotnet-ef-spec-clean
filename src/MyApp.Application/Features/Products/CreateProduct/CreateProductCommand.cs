using MediatR;

namespace MyApp.Application.Features.Products.CreateProduct;

public record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    int Stock) : IRequest<Guid>;
