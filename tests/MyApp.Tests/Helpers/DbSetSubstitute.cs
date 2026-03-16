using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace MyApp.Tests.Helpers;

public static class DbSetSubstitute
{
    /// <summary>
    /// Cria um substituto de DbSet&lt;T&gt; com os itens fornecidos como fonte de dados.
    /// Suporta operações LINQ síncronas e async (ToListAsync, CountAsync, FirstOrDefaultAsync).
    /// </summary>
    public static DbSet<T> Of<T>(params T[] items) where T : class
    {
        var data = new TestAsyncEnumerable<T>(items);
        var queryable = (IQueryable<T>)data;

        var dbSet = Substitute.For<DbSet<T>, IQueryable<T>, IAsyncEnumerable<T>>();

        ((IQueryable<T>)dbSet).Provider.Returns(queryable.Provider);
        ((IQueryable<T>)dbSet).Expression.Returns(queryable.Expression);
        ((IQueryable<T>)dbSet).ElementType.Returns(queryable.ElementType);
        ((IQueryable<T>)dbSet).GetEnumerator().Returns(_ => queryable.GetEnumerator());

        ((IAsyncEnumerable<T>)dbSet)
            .GetAsyncEnumerator(Arg.Any<CancellationToken>())
            .Returns(_ => data.GetAsyncEnumerator());

        return dbSet;
    }
}
