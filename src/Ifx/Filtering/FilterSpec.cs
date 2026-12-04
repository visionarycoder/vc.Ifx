using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace vc.Ifx.Filtering;

/// <summary>An immutable predicate independent of database query shape.</summary>
[JsonConverter(typeof(FilterSpecJsonConverterFactory))]
public sealed class FilterSpec<T>
{
    private readonly FilterNode node;
    private readonly Lazy<Expression<Func<T, bool>>> expression;
    private readonly Lazy<Func<T, bool>> compiled;

    public FilterSpec(Expression<Func<T, bool>> predicate) : this(ExpressionToFilterNode.Translate(predicate)) { }

    private FilterSpec(FilterNode node)
    {
        this.node = node;
        expression = new(() => FilterExpression.Create<T>(node));
        compiled = new(() => Predicate.Compile());
    }

    public static FilterBuilder<T> Create() => new();
    public Expression<Func<T, bool>> Predicate => expression.Value;

    /// <summary>Gets a specification matching every item.</summary>
    public static FilterSpec<T> All { get; } = new(item => true);

    /// <summary>Combines this predicate with another using AND.</summary>
    public FilterSpec<T> Where(Expression<Func<T, bool>> predicate) => And(new FilterSpec<T>(predicate));

    /// <summary>Combines two predicates using short-circuit AND.</summary>
    public FilterSpec<T> And(FilterSpec<T> other) => Combine(other, FilterCombination.And);

    /// <summary>Combines two predicates using short-circuit OR.</summary>
    public FilterSpec<T> Or(FilterSpec<T> other) => Combine(other, FilterCombination.Or);

    /// <summary>Negates this predicate.</summary>
    public FilterSpec<T> Not() => new(new FilterNegation(node));

    public bool IsSatisfiedBy(T item) => compiled.Value(item);

    public FilterNode ToFilterNode() => node;

    public static FilterSpec<T> FromFilterNode(FilterNode? filter)
    {
        if (filter is null) return All;
        var result = new FilterSpec<T>(filter);
        _ = result.Predicate;
        return result;
    }

    public IQueryable<T> Apply(IQueryable<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.Where(Predicate);
    }

    /// <summary>Applies the predicate to an in-memory sequence.</summary>
    public IEnumerable<T> Apply(IEnumerable<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.Where(compiled.Value);
    }

    private FilterSpec<T> Combine(FilterSpec<T> other, FilterCombination combination)
    {
        ArgumentNullException.ThrowIfNull(other);
        return new(new FilterGroup(combination, [node, other.node]));
    }
}
