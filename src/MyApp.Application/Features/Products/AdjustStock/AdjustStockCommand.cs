using MediatR;

namespace MyApp.Application.Features.Products.AdjustStock;

public record AdjustStockCommand(Guid ProductId, int Quantity, StockOperation Operation) : IRequest;

public enum StockOperation { Add, Remove }
