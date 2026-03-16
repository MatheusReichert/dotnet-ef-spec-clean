using System.Linq.Expressions;

namespace MyApp.Domain.Specifications;

/// <summary>
/// Descreve o que buscar — sem saber como ou de onde.
/// IQueryable, DbSet e EF ficam na Infrastructure; a spec só carrega expressões.
/// </summary>
public abstract class Specification<T>
{
    public Expression<Func<T, bool>>? Criteria { get; private set; }
    public IOrderClause<T>? Order { get; private set; }
    public int? Skip { get; private set; }
    public int? Take { get; private set; }

    protected void Where(Expression<Func<T, bool>> criteria) => Criteria = criteria;

    protected void OrderAscending<TKey>(Expression<Func<T, TKey>> keySelector) =>
        Order = new OrderClause<T, TKey>(keySelector, descending: false);

    protected void OrderDescending<TKey>(Expression<Func<T, TKey>> keySelector) =>
        Order = new OrderClause<T, TKey>(keySelector, descending: true);

    protected void Paginate(int skip, int take) { Skip = skip; Take = take; }

    // Compositores — combinam critérios via expression trees sem boxing nem reflection
    public Specification<T> And(Specification<T> other) =>
        ComposedSpecification<T>.From(Criteria.AndAlso(other.Criteria));

    public Specification<T> Or(Specification<T> other) =>
        ComposedSpecification<T>.From(Criteria.OrElse(other.Criteria));

    public Specification<T> Not() =>
        ComposedSpecification<T>.From(Criteria?.Negate());
}

// Resultado de uma composição — spec concreta sem ordering/paging (só critério)
file sealed class ComposedSpecification<T>(Expression<Func<T, bool>>? criteria) : Specification<T>
{
    // Não é possível chamar Where() no ctor primário antes de base estar pronto,
    // então usamos um factory method como ponto de entrada dos compositores.
    internal static ComposedSpecification<T> From(Expression<Func<T, bool>>? criteria)
    {
        var spec = new ComposedSpecification<T>(criteria);
        if (criteria is not null) spec.Where(criteria);
        return spec;
    }
}

// Wrapper tipado que evita boxing — IQueryable.OrderBy precisa do tipo exato da chave
public interface IOrderClause<T>
{
    IOrderedQueryable<T> Apply(IQueryable<T> query);
}

file sealed class OrderClause<T, TKey>(Expression<Func<T, TKey>> keySelector, bool descending) : IOrderClause<T>
{
    public IOrderedQueryable<T> Apply(IQueryable<T> query) =>
        descending ? query.OrderByDescending(keySelector) : query.OrderBy(keySelector);
}
