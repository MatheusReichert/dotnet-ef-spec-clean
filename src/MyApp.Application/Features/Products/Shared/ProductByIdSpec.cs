using MyApp.Domain.Entities;
using MyApp.Domain.Specifications;

namespace MyApp.Application.Features.Products.Shared;

// Lookup técnico — usado por GetProduct, UpdateProduct, DeleteProduct, AdjustStock, ApplyDiscount.
// Mora em Shared/ porque múltiplos slices do módulo Products precisam dele.
// Não é regra de negócio — é só "encontre pelo Id".
public class ProductByIdSpec : Specification<Product>
{
    public ProductByIdSpec(Guid id) => Where(p => p.Id == id);
}
