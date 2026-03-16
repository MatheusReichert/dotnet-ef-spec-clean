using MediatR;

namespace MyApp.Application.Features.Products.DeleteProduct;

public record DeleteProductCommand(Guid Id) : IRequest;
