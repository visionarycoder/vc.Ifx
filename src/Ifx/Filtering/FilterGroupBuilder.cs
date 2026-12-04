using System.Linq.Expressions;

namespace vc.Ifx.Filtering;

/// <summary>
/// A scoped builder used inside a grouped sub-clause — for example
/// <c>QuerySpec&lt;Order&gt;.Or(g => g.Where(o => o.IsPriority).And(o => o.Total &gt; 10))</c> — to
/// compose a nested, explicitly parenthesized <see cref="FilterSpec{T}"/> as a single unit before it
/// is combined into the enclosing filter.
/// </summary>
/// <typeparam name="T">The item type the predicate applies to.</typeparam>
public sealed class FilterGroupBuilder<T>
{
    /// <summary>Holds the accumulated filter for the group while clauses are being added.</summary>
    private Expression<Func<T, bool>>? predicate;

    internal FilterGroupBuilder() { }

    public FilterGroupBuilder<T> Where(Expression<Func<T, bool>> predicate) => And(predicate);

    public FilterGroupBuilder<T> And(Expression<Func<T, bool>> predicate) => Add(predicate, Expression.AndAlso);

    public FilterGroupBuilder<T> Or(Expression<Func<T, bool>> predicate) => Add(predicate, Expression.OrElse);

    public FilterGroupBuilder<T> Not(Expression<Func<T, bool>> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return And(Expression.Lambda<Func<T, bool>>(Expression.Not(predicate.Body), predicate.Parameters));
    }

    private FilterGroupBuilder<T> Add(Expression<Func<T, bool>> next, Func<Expression, Expression, BinaryExpression> combine)
    {
        ArgumentNullException.ThrowIfNull(next);
        if (predicate is null) predicate = next;
        else
        {
            Expression right = Querying.ParameterRebinder.Rebind(next.Body, next.Parameters[0], predicate.Parameters[0]);
            predicate = Expression.Lambda<Func<T, bool>>(combine(predicate.Body, right), predicate.Parameters);
        }
        return this;
    }

    internal Expression<Func<T, bool>> Build() => predicate ?? throw new InvalidOperationException("A group requires a predicate.");
}
