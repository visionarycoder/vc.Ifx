using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace vc.Ifx.Filtering;

/// <summary>An immutable predicate independent of database query shape.</summary>
[JsonConverter(typeof(FilterSpecJsonConverterFactory))]
public sealed class FilterSpec<T>(Expression<Func<T, bool>> predicate)
{
    private readonly Func<FilterNode>? snapshot;

    private FilterSpec(Expression<Func<T, bool>> predicate, Func<FilterNode> snapshot) : this(predicate) =>
        this.snapshot = snapshot;

    /// <summary>Gets the uncompiled predicate.</summary>
    public Expression<Func<T, bool>> Predicate { get; } = predicate ?? throw new ArgumentNullException(nameof(predicate));

    /// <summary>Gets a specification matching every item.</summary>
    public static FilterSpec<T> All { get; } = new(item => true);

    /// <summary>Combines this predicate with another using AND.</summary>
    public FilterSpec<T> Where(Expression<Func<T, bool>> predicate) => And(new FilterSpec<T>(predicate));

    /// <summary>Combines two predicates using short-circuit AND.</summary>
    public FilterSpec<T> And(FilterSpec<T> other) => Combine(other, Expression.AndAlso);

    /// <summary>Combines two predicates using short-circuit OR.</summary>
    public FilterSpec<T> Or(FilterSpec<T> other) => Combine(other, Expression.OrElse);

    /// <summary>Negates this predicate.</summary>
    public FilterSpec<T> Not() => new(Expression.Lambda<Func<T, bool>>(Expression.Not(Predicate.Body), Predicate.Parameters),
        () => new FilterNegation(ToFilterNode()));

    /// <summary>Snapshots the supported expression as a portable filter.</summary>
    public FilterNode ToFilterNode() => snapshot?.Invoke() ?? ExpressionToFilterNode.Translate(Predicate);

    /// <summary>Hydrates a boundary predicate without adding query shape or executing data access.</summary>
    public static FilterSpec<T> FromFilterNode(FilterNode? filter) =>
        filter is null ? All : new(FilterExpression.Create<T>(filter), () => filter);

    /// <summary>Applies the predicate to a query provider without enumerating results.</summary>
    public IQueryable<T> Apply(IQueryable<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.Where(Predicate);
    }

    /// <summary>Applies the predicate to an in-memory sequence.</summary>
    public IEnumerable<T> Apply(IEnumerable<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.Where(Predicate.Compile());
    }

    private FilterSpec<T> Combine(FilterSpec<T> other, Func<Expression, Expression, BinaryExpression> combine)
    {
        ArgumentNullException.ThrowIfNull(other);
        Expression right = new ParameterSubstitution(other.Predicate.Parameters[0], Predicate.Parameters[0]).Visit(other.Predicate.Body);
        BinaryExpression body = combine(Predicate.Body, right);
        FilterCombination combination = body.NodeType == ExpressionType.AndAlso ? FilterCombination.And : FilterCombination.Or;
        return new(Expression.Lambda<Func<T, bool>>(body, Predicate.Parameters),
            () => new FilterGroup(combination, [ToFilterNode(), other.ToFilterNode()]));
    }

    private sealed class ParameterSubstitution(ParameterExpression source, ParameterExpression target) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == source ? target : node;
    }
}
