using MediatR;

namespace MyApp.Application.Features.Products.ApplyDiscount;

public record ApplyDiscountCommand(Guid ProductId, decimal Percentual) : IRequest<decimal>;
