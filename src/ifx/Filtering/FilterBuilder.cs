using System.Linq.Expressions;
using System.Text.Json;

namespace vc.Ifx.Filtering;

/// <summary>Accumulates portable clauses left to right. Each build is an independent snapshot.</summary>
public sealed class FilterBuilder<T>
{
    private readonly List<FilterNode> clauses = [];
    private FilterCombination combination = FilterCombination.And;

    public FilterBuilder<T> Where(Expression<Func<T, bool>> predicate) => And(predicate);
    public FilterBuilder<T> And(Expression<Func<T, bool>> predicate) => Add(ExpressionToFilterNode.Translate(predicate));
    public FilterBuilder<T> Or(Expression<Func<T, bool>> predicate) => Add(ExpressionToFilterNode.Translate(predicate), FilterCombination.Or);
    public FilterBuilder<T> Not(Expression<Func<T, bool>> predicate) => Add(new FilterNegation(ExpressionToFilterNode.Translate(predicate)));

    public FilterBuilder<T> And(FilterSpec<T> filter) => Add(Snapshot(filter));
    public FilterBuilder<T> Or(FilterSpec<T> filter) => Add(Snapshot(filter), FilterCombination.Or);
    public FilterBuilder<T> Not(FilterSpec<T> filter) => Add(new FilterNegation(Snapshot(filter)));

    /// <summary>Negates the entire accumulated expression.</summary>
    public FilterBuilder<T> Not()
    {
        FilterNode negated = new FilterNegation(Build());
        clauses.Clear();
        clauses.Add(negated);
        return this;
    }

    public FilterBuilder<T> Equal<TValue>(Expression<Func<T, TValue>> member, TValue value) => Compare(member, FilterOperation.Equals, value);
    public FilterBuilder<T> NotEqual<TValue>(Expression<Func<T, TValue>> member, TValue value) => Compare(member, FilterOperation.NotEquals, value);
    public FilterBuilder<T> GreaterThan<TValue>(Expression<Func<T, TValue>> member, TValue value) => Compare(member, FilterOperation.GreaterThan, value);
    public FilterBuilder<T> GreaterThanOrEqual<TValue>(Expression<Func<T, TValue>> member, TValue value) => Compare(member, FilterOperation.GreaterOrEqual, value);
    public FilterBuilder<T> LessThan<TValue>(Expression<Func<T, TValue>> member, TValue value) => Compare(member, FilterOperation.LessThan, value);
    public FilterBuilder<T> LessThanOrEqual<TValue>(Expression<Func<T, TValue>> member, TValue value) => Compare(member, FilterOperation.LessOrEqual, value);

    public FilterBuilder<T> Contains(Expression<Func<T, string?>> member, string value) => Text(member, FilterOperation.Contains, value);
    public FilterBuilder<T> StartsWith(Expression<Func<T, string?>> member, string value) => Text(member, FilterOperation.StartsWith, value);
    public FilterBuilder<T> EndsWith(Expression<Func<T, string?>> member, string value) => Text(member, FilterOperation.EndsWith, value);

    public FilterBuilder<T> In<TValue>(Expression<Func<T, TValue>> member, IEnumerable<TValue> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        string json = JsonSerializer.Serialize(values.Select(value => ExpressionToFilterNode.Format(value)).ToArray());
        return Add(new FilterCondition(Path(member), FilterOperation.In, json));
    }

    /// <summary>Returns the portable node for existing request contracts.</summary>
    public FilterNode Build() => clauses.Count == 1 ? clauses[0] : new FilterGroup(combination, clauses);

    /// <summary>Validates the snapshot against T and returns a reusable typed specification.</summary>
    public FilterSpec<T> BuildSpec() => FilterSpec<T>.FromFilterNode(Build());

    private FilterBuilder<T> Compare<TValue>(Expression<Func<T, TValue>> member, FilterOperation operation, TValue value) =>
        Add(new FilterCondition(Path(member), operation, ExpressionToFilterNode.Format(value)));

    private FilterBuilder<T> Text(Expression<Func<T, string?>> member, FilterOperation operation, string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        string path = Path(member);
        return Add(new FilterGroup(FilterCombination.And,
            [new FilterCondition(path, FilterOperation.NotEquals, null), new FilterCondition(path, operation, value)]));
    }

    private static string Path(LambdaExpression member)
    {
        ArgumentNullException.ThrowIfNull(member);
        return ExpressionToFilterNode.GetPath(member.Body, member.Parameters[0])
            ?? throw new ArgumentException("Select a member path rooted at the parameter.", nameof(member));
    }

    private static FilterNode Snapshot(FilterSpec<T> filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return filter.ToFilterNode();
    }

    private FilterBuilder<T> Add(FilterNode node, FilterCombination next = FilterCombination.And)
    {
        if (clauses.Count > 1 && combination != next)
        {
            FilterNode previous = Build();
            clauses.Clear();
            clauses.Add(previous);
        }
        combination = next;
        clauses.Add(node);
        return this;
    }
}
