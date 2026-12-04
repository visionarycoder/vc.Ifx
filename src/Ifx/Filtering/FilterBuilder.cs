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
        FilterNode negated = new FilterNegation(BuildNode());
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

    public FilterBuilder<T> WhereIf(bool condition, Expression<Func<T, bool>> predicate) => AndIf(condition, predicate);
    public FilterBuilder<T> AndIf(bool condition, Expression<Func<T, bool>> predicate) => condition ? And(predicate) : this;
    public FilterBuilder<T> OrIf(bool condition, Expression<Func<T, bool>> predicate) => condition ? Or(predicate) : this;

    public FilterBuilder<T> And(Func<FilterBuilder<T>, FilterBuilder<T>> group) => Add(Group(group));
    public FilterBuilder<T> Or(Func<FilterBuilder<T>, FilterBuilder<T>> group) => Add(Group(group), FilterCombination.Or);
    public FilterBuilder<T> AndNot(Func<FilterBuilder<T>, FilterBuilder<T>> group) => Add(new FilterNegation(Group(group)));
    public FilterBuilder<T> OrNot(Func<FilterBuilder<T>, FilterBuilder<T>> group) => Add(new FilterNegation(Group(group)), FilterCombination.Or);
    public FilterBuilder<T> AndNot(FilterSpec<T> spec) => Not(spec);
    public FilterBuilder<T> OrNot(FilterSpec<T> spec) => Add(new FilterNegation(Snapshot(spec)), FilterCombination.Or);
    public FilterBuilder<T> AndNot(Expression<Func<T, bool>> predicate) => Not(predicate);
    public FilterBuilder<T> OrNot(Expression<Func<T, bool>> predicate) => OrNot(new FilterSpec<T>(predicate));

    private static FilterNode Group(Func<FilterBuilder<T>, FilterBuilder<T>> group)
    {
        ArgumentNullException.ThrowIfNull(group);
        var builder = group(new());
        if (builder is null || builder.clauses.Count == 0) throw new InvalidOperationException("A group requires a predicate.");
        return builder.BuildNode();
    }

    public FilterBuilder<T> IsTrue(Expression<Func<T, bool>> member) => Equal(member, true);
    public FilterBuilder<T> IsFalse(Expression<Func<T, bool>> member) => Equal(member, false);
    public FilterBuilder<T> IsNull<V>(Expression<Func<T, V>> member) => Add(new FilterCondition(Path(member), FilterOperation.Equals, null));
    public FilterBuilder<T> IsNotNull<V>(Expression<Func<T, V>> member) => Add(new FilterCondition(Path(member), FilterOperation.NotEquals, null));
    public FilterBuilder<T> IsEmpty(Expression<Func<T, string?>> member) => Equal(member, "");
    public FilterBuilder<T> IsNotEmpty(Expression<Func<T, string?>> member) => And(g => g.IsNotNull(member).NotEqual(member, ""));
    public FilterBuilder<T> IsNullOrWhiteSpace(Expression<Func<T, string?>> member) =>
        Add(new FilterCondition(Path(member), FilterOperation.IsNullOrWhiteSpace, null));

    public FilterBuilder<T> Between<V>(Expression<Func<T, V>> member, V lower, V upper, bool includeLower = true, bool includeUpper = true) =>
        And(g => g.Compare(member, includeLower ? FilterOperation.GreaterOrEqual : FilterOperation.GreaterThan, lower)
            .Compare(member, includeUpper ? FilterOperation.LessOrEqual : FilterOperation.LessThan, upper));

    public FilterBuilder<T> NotBetween<V>(Expression<Func<T, V>> member, V lower, V upper, bool includeLower = true, bool includeUpper = true) =>
        AndNot(g => g.Between(member, lower, upper, includeLower, includeUpper));

    public FilterBuilder<T> OnDate(Expression<Func<T, DateTime>> member, DateOnly day) =>
        day == DateOnly.MaxValue ? GreaterThanOrEqual(member, day.ToDateTime(TimeOnly.MinValue))
            : Between(member, day.ToDateTime(TimeOnly.MinValue), day.AddDays(1).ToDateTime(TimeOnly.MinValue), includeUpper: false);

    public FilterBuilder<T> NotIn<V>(Expression<Func<T, V>> member, IEnumerable<V> values) => AndNot(g => g.In(member, values));

    public FilterBuilder<T> CompareMembers<V>(Expression<Func<T, V>> left, FilterOperation operation, Expression<Func<T, V>> right) =>
        Add(new FilterMemberComparison(Path(left), operation, Path(right)));

    public FilterBuilder<T> Any<E>(Expression<Func<T, IEnumerable<E>>> member, Expression<Func<E, bool>> predicate) =>
        Add(new FilterCollectionCondition(Path(member), FilterOperation.Any, ExpressionToFilterNode.Translate(predicate)));

    public FilterBuilder<T> All<E>(Expression<Func<T, IEnumerable<E>>> member, Expression<Func<E, bool>> predicate) =>
        Add(new FilterCollectionCondition(Path(member), FilterOperation.All, ExpressionToFilterNode.Translate(predicate)));

    public FilterBuilder<T> None<E>(Expression<Func<T, IEnumerable<E>>> member, Expression<Func<E, bool>> predicate) =>
        AndNot(g => g.Any(member, predicate));

    public FilterBuilder<T> HasElements<E>(Expression<Func<T, IEnumerable<E>>> member) =>
        Add(new FilterCollectionCondition(Path(member), FilterOperation.HasElements, null));

    /// <summary>Returns the portable node for existing request contracts.</summary>
    public FilterNode BuildNode() => clauses.Count == 1 ? clauses[0] : new FilterGroup(combination, clauses);

    /// <summary>Validates the snapshot against T and returns a reusable typed specification.</summary>
    public FilterSpec<T> Build() => FilterSpec<T>.FromFilterNode(BuildNode());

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
            FilterNode previous = BuildNode();
            clauses.Clear();
            clauses.Add(previous);
        }
        combination = next;
        clauses.Add(node);
        return this;
    }
}
