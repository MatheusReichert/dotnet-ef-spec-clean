# dotnet-ef-spec-clean

Template de API .NET com Clean Architecture, EF Core e o padrão Specification no lugar do Repository.

## Stack

- .NET 10 · ASP.NET Core Minimal APIs
- Entity Framework Core 9 (SQLite in-memory para dev/testes)
- MediatR · FluentValidation
- Outbox pattern para domain events

---

## Por que Specification em vez de Repository?

### O problema com Repository + EF Core

O padrão Repository faz sentido quando você precisa abstrair completamente o mecanismo de persistência — trocar SQL por arquivo, Redis, API externa, etc. Com EF Core, essa abstração raramente se justifica porque:

1. **`IQueryable` já é a abstração.** O `DbSet<T>` implementa `IQueryable<T>`, que é justamente a interface projetada para queries compostas e traduzíveis. Embrulhar isso num repositório troca uma abstração bem definida por uma mais limitada.

2. **Repositórios genéricos explodem em métodos.** Cada nova combinação de filtro vira um `GetByNameAndPriceRange`, `GetActiveOrderedByName`, `GetPagedByCategory`... O repositório cresce indefinidamente e nenhum método é reutilizável.

3. **Repositórios específicos duplicam EF.** `ProductRepository` que só chama `_context.Products.Where(...).ToListAsync()` não adiciona nada — é código de cerimônia.

4. **Testabilidade não melhora.** Mockar `IProductRepository` parece mais simples, mas você está testando um mock, não o comportamento real de `IQueryable`. Um `DbContext` in-memory (ou SQLite in-memory) testa a query de verdade com custo semelhante.

### A solução: Specification + DbContext direto

Em vez de esconder o `DbContext` atrás de um repositório, expõe-se `IAppDbContext` (interface mínima com os `DbSet`s) e encapsula-se **o quê buscar** em objetos `Specification<T>`.

```
IAppDbContext          →  como acessar  (infraestrutura)
Specification<T>       →  o que buscar  (regra / intenção)
SpecificationEvaluator →  tradução      (IQueryable + EF)
```

O handler compõe os dois:

```csharp
// GetProductHandler.cs
var spec = new ProductByIdSpec(query.Id);

return await db.Products
    .WithSpec(spec)                  // aplica WHERE
    .Select(p => new ProductDetailDto(...))   // projeção → SQL otimizado
    .FirstOrDefaultAsync(ct);
```

O EF Core traduz tudo para uma única query SQL. Nenhum dado extra é carregado em memória.

---

## Como a Specification funciona aqui

### Classe base (`Specification<T>`)

```csharp
public abstract class Specification<T>
{
    public Expression<Func<T, bool>>? Criteria { get; private set; }
    public IOrderClause<T>?           Order    { get; private set; }
    public int?                        Skip     { get; private set; }
    public int?                        Take     { get; private set; }

    protected void Where(Expression<Func<T, bool>> criteria) => Criteria = criteria;
    protected void OrderAscending<TKey>(Expression<Func<T, TKey>> key)  => ...;
    protected void OrderDescending<TKey>(Expression<Func<T, TKey>> key) => ...;
    protected void Paginate(int skip, int take) { ... }
}
```

A spec não executa nada. Ela carrega **expression trees** — estruturas de dados que o EF sabe traduzir para SQL. O `SpecificationEvaluator` as aplica sobre um `IQueryable`:

```csharp
public static IQueryable<T> WithSpec<T>(this IQueryable<T> query, Specification<T> spec)
{
    if (spec.Criteria is not null) query = query.Where(spec.Criteria);
    if (spec.Order    is not null) query = spec.Order.Apply(query);
    if (spec.Skip.HasValue)        query = query.Skip(spec.Skip.Value);
    if (spec.Take.HasValue)        query = query.Take(spec.Take.Value);
    return query;
}
```

---

## Três tipos de Specification neste projeto

### 1. Lookup técnico — `ProductByIdSpec`

Não é regra de negócio. É só "encontre pelo Id". Fica em `Shared/` porque vários handlers precisam dele.

```csharp
public class ProductByIdSpec : Specification<Product>
{
    public ProductByIdSpec(Guid id) => Where(p => p.Id == id);
}
```

Uso em cinco handlers diferentes (`GetProduct`, `UpdateProduct`, `DeleteProduct`, `AdjustStock`, `ApplyDiscount`) sem nenhum código duplicado.

### 2. Filtro com paginação — `ProductFilterSpec` / `ProductFilterPagedSpec`

Filtros opcionais compostos numa única spec. A versão paginada herda da base e adiciona `Paginate`:

```csharp
public class ProductFilterSpec : Specification<Product>
{
    public ProductFilterSpec(string? name, decimal? minPrice, decimal? maxPrice)
    {
        Where(p =>
            (name     == null || p.Name.Value.Contains(name)) &&
            (minPrice == null || p.Price.Amount >= minPrice)  &&
            (maxPrice == null || p.Price.Amount <= maxPrice));

        OrderAscending(p => p.Name.Value);
    }
}

public class ProductFilterPagedSpec : ProductFilterSpec
{
    public ProductFilterPagedSpec(..., int page, int pageSize)
        : base(name, minPrice, maxPrice)
    {
        Paginate((page - 1) * pageSize, pageSize);
    }
}
```

O handler conta o total com a spec sem paginação e busca a página com a spec paginada — duas queries, zero repositório:

```csharp
var total = await db.Products.WithSpec(filterSpec).CountAsync(ct);
var items = await db.Products.WithSpec(pagedSpec).Select(...).ToListAsync(ct);
```

### 3. Regras de domínio combináveis — `ProductDomainSpecs`

Specs que expressam conceitos do negócio com nome, combináveis entre si:

```csharp
public class ActiveProductSpec : Specification<Product>
{
    public ActiveProductSpec() => Where(p => p.IsActive);
}

public class InStockSpec : Specification<Product>
{
    public InStockSpec() => Where(p => p.Stock > 0);
}

// Composição via And() — combina expression trees sem reflection
public class AvailableForOperationSpec : Specification<Product>
{
    public AvailableForOperationSpec() =>
        Where(new ActiveProductSpec().And(new InStockSpec()).Criteria!);
}
```

`And()` e `Or()` combinam os `Expression<Func<T, bool>>` diretamente via `Expression.AndAlso` / `Expression.OrElse`, com substituição de parâmetros. O EF Core recebe uma única expressão e gera um único `WHERE` com `AND`/`OR`.

> **Nota:** specs compostas via `And()`/`Or()` perdem `Order`, `Skip` e `Take` dos operandos — apenas `Criteria` é combinado. Use a herança (como `ProductFilterPagedSpec`) quando precisar de ordenação + paginação.

---

## Como a composição funciona internamente

`And()` e `Or()` operam diretamente sobre `Expression<Func<T, bool>>` — não há reflection, boxing ou interceptação em runtime. O processo é:

1. Ambos os lambdas têm parâmetros distintos (`p₁`, `p₂`) mesmo sendo do mesmo tipo.
2. `ParameterReplacer` substitui `p₂` por `p₁` no corpo da segunda expressão.
3. `Expression.AndAlso(left.Body, rightBody)` combina os dois corpos num único nó de expressão.
4. O lambda resultante tem um único parâmetro e um único corpo — o EF Core o traduz para `WHERE a AND b`.

```csharp
// O que você escreve:
new ActiveProductSpec().And(new InStockSpec())

// Expression tree gerada (simplificado):
p => p.IsActive && p.Stock > 0

// SQL emitido pelo EF:
-- WHERE "p"."IsActive" = 1 AND "p"."Stock" > 0
```

Nenhuma query intermediária é executada. O `IQueryable` permanece lazy até o `await`.

---

## Quando promover uma spec para `Domain/`

A regra de bolso:

- **`Application/Features/.../Shared/`** — spec usada por múltiplos handlers do mesmo módulo (ex: `ProductByIdSpec`, `ProductDomainSpecs`).
- **`Domain/Specifications/`** — spec que expressa uma regra usada por mais de um módulo de domínio (ex: se `OrderModule` também precisar de `ActiveProductSpec`).

Specs de lookup técnico (`ById`, `BySlug`) raramente sobem para o domínio — não expressam linguagem do negócio.

---

## Comparação direta

| Cenário | Repository | Specification + DbContext |
|---|---|---|
| Novo filtro | Novo método no repositório | Nova spec ou parâmetro na existente |
| Reuso de critério | Difícil — método retorna `IEnumerable` já materializado | Trivial — spec é objeto, combina com `And()`/`Or()` |
| Projeção (SELECT parcial) | Expõe entidade completa ou DTO fixo no repositório | Handler define o `Select()` após `WithSpec()` |
| Contagem paginada | Dois métodos no repositório (`GetPaged` + `Count`) | Duas queries com specs independentes |
| Teste | Mock do repositório (não testa a query) | SQLite in-memory testa a query real |
| SQL gerado | Opaco (dentro do repositório) | Visível — handler controla toda a chain |

---

## Estrutura de pastas

```
src/
  MyApp.Domain/
    Entities/          # Aggregates (Product)
    Specifications/    # Specification<T> + ExpressionExtensions
    ValueObjects/      # Money, ProductName
    Events/            # IDomainEvent, ProductEvents
    Exceptions/        # DomainException

  MyApp.Application/
    Common/
      IAppDbContext.cs            # Abstração mínima do DbContext
      SpecificationEvaluator.cs   # Extensão WithSpec()
      Behaviors/                  # ValidationBehavior (MediatR pipeline)
    Features/Products/
      Shared/          # ProductByIdSpec, ProductDomainSpecs
      GetProducts/     # ProductFilterSpec, ProductFilterPagedSpec
      CreateProduct/   # Command + Handler + Validator
      UpdateProduct/
      DeleteProduct/
      GetProduct/
      AdjustStock/
      ApplyDiscount/

  MyApp.Infrastructure/
    Data/
      AppDbContext.cs   # Implementa IAppDbContext, publica events via Outbox
      Configurations/   # EF fluent config (ComplexProperty para Value Objects)
      SeedData.cs
    Outbox/             # OutboxMessage + OutboxProcessor (background service)

  MyApp.Api/
    Common/
      ExceptionHandler.cs   # IExceptionHandler global
    Features/Products/
      ProductsEndpoints.cs  # Minimal API endpoints

tests/
  MyApp.Tests/
    Domain/             # Testes de Product, Money, ProductName, Specification
    Application/        # Testes de handlers com DbSet mockado
    Infrastructure/     # Testes de AppDbContext (SQLite in-memory)
    Helpers/            # DbSetSubstitute, AsyncQueryableHelper, TestDbContextFactory
```
