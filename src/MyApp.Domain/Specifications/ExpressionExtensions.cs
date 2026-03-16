using System.Linq.Expressions;

namespace MyApp.Domain.Specifications;

public static class ExpressionExtensions
{
    /// <summary>
    /// Combina dois predicados com AND. Se um dos lados for null, retorna o outro.
    /// </summary>
    public static Expression<Func<T, bool>>? AndAlso<T>(
        this Expression<Func<T, bool>>? left,
        Expression<Func<T, bool>>? right)
    {
        if (left is null) return right;
        if (right is null) return left;

        var param = left.Parameters[0];
        var rightBody = ParameterReplacer.Replace(right.Body, right.Parameters[0], param);
        return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(left.Body, rightBody), param);
    }

    /// <summary>
    /// Combina dois predicados com OR. Se um dos lados for null, retorna o outro.
    /// </summary>
    public static Expression<Func<T, bool>>? OrElse<T>(
        this Expression<Func<T, bool>>? left,
        Expression<Func<T, bool>>? right)
    {
        if (left is null) return right;
        if (right is null) return left;

        var param = left.Parameters[0];
        var rightBody = ParameterReplacer.Replace(right.Body, right.Parameters[0], param);
        return Expression.Lambda<Func<T, bool>>(Expression.OrElse(left.Body, rightBody), param);
    }

    /// <summary>
    /// Nega um predicado com NOT.
    /// </summary>
    public static Expression<Func<T, bool>>? Negate<T>(
        this Expression<Func<T, bool>>? expr) =>
        expr is null ? null
            : Expression.Lambda<Func<T, bool>>(Expression.Not(expr.Body), expr.Parameters[0]);
}

/// <summary>
/// Substitui um parâmetro de expressão por outro — necessário ao combinar dois lambdas
/// que possuem parâmetros distintos (mesmo tipo, instâncias diferentes).
/// </summary>
file sealed class ParameterReplacer(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
{
    public static Expression Replace(Expression body, ParameterExpression from, ParameterExpression to) =>
        new ParameterReplacer(from, to).Visit(body);

    protected override Expression VisitParameter(ParameterExpression node) =>
        node == from ? to : base.VisitParameter(node);
}
