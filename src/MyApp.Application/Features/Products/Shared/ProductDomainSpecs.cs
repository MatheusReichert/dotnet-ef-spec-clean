using MyApp.Domain.Entities;
using MyApp.Domain.Specifications;

namespace MyApp.Application.Features.Products.Shared;

// Specs de regras de domínio do módulo Products.
//
// Diferente de ProductByIdSpec (lookup técnico), estas specs expressam
// conceitos do negócio com nome — são combináveis entre si e com specs de outros slices.
//
// Candidatas a subir para Domain/ se outro módulo precisar das mesmas regras.

public class ActiveProductSpec : Specification<Product>
{
    public ActiveProductSpec() => Where(p => p.IsActive);
}

public class InStockSpec : Specification<Product>
{
    public InStockSpec() => Where(p => p.Stock > 0);
}

public class InPriceRangeSpec : Specification<Product>
{
    public InPriceRangeSpec(decimal min, decimal max) =>
        Where(p => p.Price.Amount >= min && p.Price.Amount <= max);
}

// Exemplo de composição usada por múltiplos slices:
// CreateOrderHandler, ApplyDiscountHandler, AdjustStockHandler
// todos precisam saber se um produto está disponível para operação.
public class AvailableForOperationSpec : Specification<Product>
{
    public AvailableForOperationSpec() =>
        Where(new ActiveProductSpec().And(new InStockSpec()).Criteria!);
}
