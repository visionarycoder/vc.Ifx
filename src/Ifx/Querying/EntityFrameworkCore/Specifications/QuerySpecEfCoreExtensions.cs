using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using vc.Ifx.Querying;

namespace vc.Ifx.Querying.EntityFrameworkCore.Specifications;

/// <summary>
/// Entity Framework Core execution extensions for <see cref="QuerySpec{T}"/>: no-tracking reads,
/// typed <c>Include</c> application, and paging using sequential page and count queries.
/// </summary>
public static class QuerySpecEfCoreExtensions
{
    public static QuerySpec<T> AsTracking<T>(this QuerySpec<T> spec) where T : class =>
        spec.ConfigureSource(q => q.AsTracking()).SetTracking(true);

    public static QuerySpec<T> AsNoTracking<T>(this QuerySpec<T> spec) where T : class =>
        spec.ConfigureSource(q => q.AsNoTracking()).SetTracking(false);

    public static QuerySpec<T> AsSplitQuery<T>(this QuerySpec<T> spec) where T : class =>
        spec.ConfigureSource(q => q.AsSplitQuery());

    public static QuerySpec<T> TagWith<T>(this QuerySpec<T> spec, string tag) where T : class
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tag);
        return spec.ConfigureSource(q => q.TagWith(tag));
    }

    /// <summary>Accepts EF's native Include and ThenInclude chain, including collection navigations.</summary>
    public static QuerySpec<T> WithIncludes<T>(this QuerySpec<T> spec, Func<IQueryable<T>, Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<T, object?>> includes) where T : class
    {
        ArgumentNullException.ThrowIfNull(includes);
        return spec.ConfigureSource(includes);
    }

    public static Task<List<TResult>> ToListAsync<T, TResult>(this QuerySpec<T, TResult> spec, CancellationToken cancellationToken = default) =>
        spec.ToQueryable(ProjectionPreparation<T>.Apply).ToListAsync(cancellationToken);

    public static Task<T?> FirstOrDefaultAsync<T>(this QuerySpec<T> spec, CancellationToken cancellationToken = default) where T : class =>
        Prepare(spec.ToQueryable(), spec).FirstOrDefaultAsync(cancellationToken);

    public static Task<T?> SingleOrDefaultAsync<T>(this QuerySpec<T> spec, CancellationToken cancellationToken = default) where T : class =>
        Prepare(spec.ToQueryable(), spec).SingleOrDefaultAsync(cancellationToken);

    public static Task<CursorPage<T>> ToCursorPageAsync<T>(this QuerySpec<T> spec, CursorRequest request, CancellationToken cancellationToken = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(request);
        return spec.AfterCursor(request.After).ToCursorPageAsync(request.Size, cancellationToken);
    }

    /// <summary>Applies an intentional SQL LIKE pattern. Wildcards and collation follow the provider.</summary>
    public static QuerySpec<T> WhereLike<T>(this QuerySpec<T> spec, Expression<Func<T, string?>> member, string pattern, string? escape = null)
    {
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentNullException.ThrowIfNull(member);
        ArgumentNullException.ThrowIfNull(pattern);
        if (escape is { Length: not 1 }) throw new ArgumentException("Specify one escape character.", nameof(escape));
        Expression<Func<string?, bool>> match = escape is null
            ? value => EF.Functions.Like(value, pattern)
            : value => EF.Functions.Like(value, pattern, escape);
        Expression body = ParameterRebinder.Rebind(match.Body, match.Parameters[0], member.Body);
        return spec.Where(Expression.Lambda<Func<T, bool>>(body, member.Parameters));
    }

    /// <summary>
    /// Caches the generic Entity Framework Core Include method used to apply typed include expressions.
    /// </summary>
    private static readonly MethodInfo IncludeMethod = typeof(EntityFrameworkQueryableExtensions)
        .GetMethods(BindingFlags.Public | BindingFlags.Static)
        .Single(method => method.Name == nameof(EntityFrameworkQueryableExtensions.Include)
                           && method.GetGenericArguments().Length == 2
                           && method.GetParameters()[1].ParameterType.IsGenericType
                           && method.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Expression<>));

    /// <summary>
    /// Applies filtering, ordering, paging and registered <c>Include</c> paths, then executes the
    /// query with <see cref="EntityFrameworkQueryableExtensions.AsNoTracking{TEntity}"/> semantics.
    /// </summary>
    public static async Task<List<T>> ToListAsync<T>(this QuerySpec<T> spec, CancellationToken cancellationToken = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(spec);
        IQueryable<T> query = Prepare(spec.ToQueryable(), spec);
        return await query.ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Executes the filtered query and then its matching total count, returning a
    /// <see cref="PagedResult{T}"/>. The count query ignores paging (Skip/Take) but honors the filter.
    /// </summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(this QuerySpec<T> spec, CancellationToken cancellationToken = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(spec);

        IQueryable<T> pagedQuery = Prepare(spec.ToQueryable(), spec);
        IQueryable<T> unpagedQuery = spec.ToUnpagedQueryable();

        List<T> items = await pagedQuery.ToListAsync(cancellationToken).ConfigureAwait(false);
        int count = await unpagedQuery.CountAsync(cancellationToken).ConfigureAwait(false);

        return new PagedResult<T>(items, count);
    }

    /// <summary>Counts the filtered results without paging.</summary>
    public static Task<int> CountAsync<T>(this QuerySpec<T> spec, CancellationToken cancellationToken = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(spec);
        return spec.ToUnpagedQueryable().CountAsync(cancellationToken);
    }

    /// <summary>Checks whether the filtered query has results without paging.</summary>
    public static Task<bool> AnyAsync<T>(this QuerySpec<T> spec, CancellationToken cancellationToken = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(spec);
        return spec.ToUnpagedQueryable().AnyAsync(cancellationToken);
    }

    /// <summary>
    /// Executes cursor (keyset) pagination: seeks directly past the cursor supplied via
    /// <see cref="QuerySpec{T}.AfterCursor"/> using an indexed <c>WHERE</c> predicate instead of
    /// <c>OFFSET</c>, so throughput stays flat at any page depth. Requires
    /// <see cref="QuerySpec{T}.UseKey{TKey}"/> to have been called. Applies registered
    /// <c>Include</c> paths and <see cref="EntityFrameworkQueryableExtensions.AsNoTracking{TEntity}"/>.
    /// </summary>
    public static async Task<CursorPage<T>> ToCursorPageAsync<T>(this QuerySpec<T> spec, int pageSize, CancellationToken cancellationToken = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(spec);
        if (pageSize is < 1 or int.MaxValue) throw new ArgumentOutOfRangeException(nameof(pageSize), pageSize, "Page size must be 1 or greater.");

        IQueryable<T> query = Prepare(spec.BuildCursorQueryable(pageSize + 1), spec);
        List<T> rows = await query.ToListAsync(cancellationToken).ConfigureAwait(false);

        bool hasMore = rows.Count > pageSize;
        if (hasMore) rows.RemoveAt(rows.Count - 1);
        string? nextCursor = hasMore ? spec.BuildCursor(rows[^1]) : null;
        return new CursorPage<T>(rows, nextCursor);
    }

    /// <summary>
    /// Applies the registered include expressions to an Entity Framework Core query.
    /// </summary>
    /// <typeparam name="T">The entity type being queried.</typeparam>
    /// <param name="query">The base query to extend.</param>
    /// <param name="spec">The query specification that provides include expressions.</param>
    /// <returns>The query with each registered include applied.</returns>
    private static IQueryable<T> Prepare<T>(IQueryable<T> query, QuerySpec<T> spec) where T : class
    {
        foreach (LambdaExpression include in spec.Includes)
        {
            MethodInfo generic = IncludeMethod.MakeGenericMethod(typeof(T), include.ReturnType);
            query = (IQueryable<T>)generic.Invoke(null, [query, include])!;
        }
        return spec.Tracking == true ? query.AsTracking() : query.AsNoTracking();
    }

    private static IQueryable<T> PrepareProjection<T>(QuerySpec<T> spec) where T : class =>
        Prepare(spec.ToQueryable(), spec);

    private static class ProjectionPreparation<T>
    {
        // EF's include and tracking operators require reference types. Scalar sources can still be projected.
        internal static readonly Func<QuerySpec<T>, IQueryable<T>> Apply = typeof(T).IsValueType
            ? static spec => spec.ToQueryable()
            : ((Func<QuerySpec<object>, IQueryable<object>>)PrepareProjection<object>).Method
                .GetGenericMethodDefinition().MakeGenericMethod(typeof(T))
                .CreateDelegate<Func<QuerySpec<T>, IQueryable<T>>>();
    }
}
