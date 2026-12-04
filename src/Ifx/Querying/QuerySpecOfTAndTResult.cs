using System.Linq.Expressions;
using vc.Ifx.Filtering;

namespace vc.Ifx.Querying;

/// <summary>A local provider query with a typed projection.</summary>
public sealed class QuerySpec<T, TResult>
{
    private readonly QuerySpec<T> source;
    private readonly Expression<Func<T, TResult>> selector;

    internal QuerySpec(QuerySpec<T> source, Expression<Func<T, TResult>> selector)
    {
        this.source = source;
        this.selector = selector ?? throw new ArgumentNullException(nameof(selector));
    }

    public IQueryable<TResult> ToQueryable() => source.ToQueryable().Select(selector);

    /// <summary>Applies the query shape before projecting.</summary>
    public IQueryable<TResult> Apply(IQueryable<T> query) => source.Apply(query).Select(selector);
}
