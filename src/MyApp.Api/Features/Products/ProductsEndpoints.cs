using MediatR;
using MyApp.Application.Features.Products.AdjustStock;
using MyApp.Application.Features.Products.ApplyDiscount;
using MyApp.Application.Features.Products.CreateProduct;
using MyApp.Application.Features.Products.DeleteProduct;
using MyApp.Application.Features.Products.GetProduct;
using MyApp.Application.Features.Products.GetProducts;
using MyApp.Application.Features.Products.UpdateProduct;

namespace MyApp.Api.Features.Products;

public static class ProductsEndpoints
{
    public static IEndpointRouteBuilder MapProductsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/products").WithTags("Products");

        group.MapGet("/", async (
            IMediator mediator,
            string? name,
            decimal? minPrice,
            decimal? maxPrice,
            int page = 1,
            int pageSize = 10,
            CancellationToken ct = default) =>
        {
            return Results.Ok(await mediator.Send(new GetProductsQuery(name, minPrice, maxPrice, page, pageSize), ct));
        });

        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            var product = await mediator.Send(new GetProductQuery(id), ct);
            return product is null ? Results.NotFound() : Results.Ok(product);
        }).WithName("GetProduct");

        group.MapPost("/", async (CreateProductCommand cmd, IMediator mediator, CancellationToken ct) =>
        {
            var id = await mediator.Send(cmd, ct);
            return Results.CreatedAtRoute("GetProduct", new { id }, new { id });
        });

        group.MapPut("/{id:guid}", async (Guid id, UpdateProductRequest req, IMediator mediator, CancellationToken ct) =>
        {
            await mediator.Send(new UpdateProductCommand(id, req.Name, req.Description, req.Price), ct);
            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            await mediator.Send(new DeleteProductCommand(id), ct);
            return Results.NoContent();
        });

        group.MapPatch("/{id:guid}/stock", async (Guid id, AdjustStockRequest req, IMediator mediator, CancellationToken ct) =>
        {
            await mediator.Send(new AdjustStockCommand(id, req.Quantity, req.Operation), ct);
            return Results.NoContent();
        });

        group.MapPatch("/{id:guid}/discount", async (Guid id, ApplyDiscountRequest req, IMediator mediator, CancellationToken ct) =>
        {
            var newPrice = await mediator.Send(new ApplyDiscountCommand(id, req.Percentual), ct);
            return Results.Ok(new { newPrice });
        });

        return app;
    }
}

public record UpdateProductRequest(string Name, string Description, decimal Price);
public record AdjustStockRequest(int Quantity, StockOperation Operation);
public record ApplyDiscountRequest(decimal Percentual);
