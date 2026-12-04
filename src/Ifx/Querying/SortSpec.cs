using System.Linq.Expressions;
using vc.Ifx.Filtering;

namespace vc.Ifx.Querying;

public sealed class SortSpec<T>
{
    private readonly SortClause[] clauses;

    private SortSpec(SortClause[] clauses) => this.clauses = clauses;

    public IReadOnlyList<SortClause> Clauses => Array.AsReadOnly(clauses);

    public static SortSpec<T> OrderBy<TKey>(Expression<Func<T, TKey>> key, SortDirection direction = SortDirection.Ascending) =>
        new([Clause(key, direction)]);

    public SortSpec<T> ThenBy<TKey>(Expression<Func<T, TKey>> key, SortDirection direction = SortDirection.Ascending) =>
        new([.. clauses, Clause(key, direction)]);

    private static SortClause Clause(LambdaExpression key, SortDirection direction)
    {
        ArgumentNullException.ThrowIfNull(key);
        if (!Enum.IsDefined(direction)) throw new ArgumentOutOfRangeException(nameof(direction));
        return new(ExpressionToFilterNode.GetPath(key.Body, key.Parameters[0])
            ?? throw new ArgumentException("Expected a member path.", nameof(key)), direction);
    }
}
