using Microsoft.EntityFrameworkCore;
using MyApp.Domain.Specifications;

namespace MyApp.Application.Common;

public static class SpecificationEvaluator
{
    public static IQueryable<T> WithSpec<T>(this IQueryable<T> query, Specification<T> spec) where T : class
    {
        if (spec.Criteria is not null)
            query = query.Where(spec.Criteria);

        if (spec.Order is not null)
            query = spec.Order.Apply(query);

        if (spec.Skip.HasValue)
            query = query.Skip(spec.Skip.Value);

        if (spec.Take.HasValue)
            query = query.Take(spec.Take.Value);

        return query;
    }
}
