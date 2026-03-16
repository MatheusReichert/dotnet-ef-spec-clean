using MediatR;

namespace MyApp.Application.Features.Products.GetProduct;

public record GetProductQuery(Guid Id) : IRequest<ProductDetailDto?>;

public record ProductDetailDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    string Currency,
    int Stock,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
