using System.Linq.Expressions;
using vc.Ifx.Filtering;

namespace vc.Ifx.Querying;

internal sealed class QueryPlan<T>
{
    /// <summary>Stores the base queryable that all composed operations are applied to.</summary>
    private IQueryable<T> source;

    internal void ConfigureSource(Func<IQueryable<T>, IQueryable<T>> transform) => source = transform(source);

    /// <summary>Stores the composed filter specification, when filtering has been requested.</summary>
    private FilterGroupBuilder<T>? filter;
    private readonly Lazy<Paging.CursorCodec<T>> codec;
    private int pageLimit = int.MaxValue;

    internal void LimitPages(int limit) => pageLimit = Math.Min(pageLimit, limit);

    private void ValidatePage(int size)
    {
        if (size > pageLimit) throw new ArgumentOutOfRangeException(nameof(size), "Filter policy page size exceeded.");
    }

    internal bool Distinct { get; set; }
    internal bool? Tracking { get; set; }

    /// <summary>Stores the registered sort keys in the order they should be applied.</summary>
    private readonly List<(LambdaExpression KeySelector, SortDirection Direction)> ordering = [];

    /// <summary>Stores provider-specific eager-load expressions to be applied by execution extensions.</summary>
    private readonly List<LambdaExpression> includes = [];

    /// <summary>Stores the number of rows to skip for offset paging.</summary>
    private int? skip;

    /// <summary>Stores the number of rows to take for offset paging.</summary>
    private int? take;

    /// <summary>Stores the stable key selector used to guarantee deterministic cursor ordering.</summary>
    private LambdaExpression? key;

    /// <summary>Stores the opaque cursor token used to resume keyset pagination.</summary>
    private string? cursorToken;

    /// <summary>Initializes a query specification over the supplied source sequence.</summary>
    /// <param name="source">The base queryable to compose against.</param>
    private QueryPlan(IQueryable<T> source)
    {
        this.source = source;
        codec = new(() => new(EffectiveOrdering()));
    }

    /// <summary>Starts a new query composition over <paramref name="source"/>.</summary>
    public static QueryPlan<T> For(IQueryable<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new QueryPlan<T>(source);
    }

    /// <summary>Gets the navigation paths registered via <see cref="Include{TProperty}"/>, for provider extensions to apply.</summary>
    public IReadOnlyList<LambdaExpression> Includes => includes.AsReadOnly();

    internal void ClearOrdering() => ordering.Clear();

    internal void Where(Expression<Func<T, bool>> predicate) => (filter ??= new()).And(predicate);

    internal void Or(Expression<Func<T, bool>> predicate) => (filter ??= new()).Or(predicate);

    // ─── Sorting ─────────────────────────────────────────────────────────────

    /// <summary>Adds an ascending sort key. The first call establishes the primary sort; subsequent calls add tie-breakers.</summary>
    public QueryPlan<T> OrderBy<TKey>(Expression<Func<T, TKey>> keySelector) => AddOrdering(keySelector, SortDirection.Ascending);

    /// <summary>Adds a descending sort key. The first call establishes the primary sort; subsequent calls add tie-breakers.</summary>
    public QueryPlan<T> OrderByDescending<TKey>(Expression<Func<T, TKey>> keySelector) => AddOrdering(keySelector, SortDirection.Descending);

    /// <summary>Adds an ascending tie-breaker sort key. Alias for <see cref="OrderBy{TKey}"/> for readability at call sites.</summary>
    public QueryPlan<T> ThenBy<TKey>(Expression<Func<T, TKey>> keySelector) => AddOrdering(keySelector, SortDirection.Ascending);

    /// <summary>Adds a descending tie-breaker sort key. Alias for <see cref="OrderByDescending{TKey}"/> for readability at call sites.</summary>
    public QueryPlan<T> ThenByDescending<TKey>(Expression<Func<T, TKey>> keySelector) => AddOrdering(keySelector, SortDirection.Descending);

    /// <summary>
    /// Hydrates (appends) sort clauses from the portable <see cref="SortClause"/> shape deserialized
    /// from a request DTO.
    /// </summary>
    public QueryPlan<T> ApplySort(IEnumerable<SortClause>? clauses)
    {
        if (clauses is null) return this;
        foreach (SortClause clause in clauses)
        {
            if (!Enum.IsDefined(clause.Direction)) throw new ArgumentException("Unknown sort direction.", nameof(clauses));
            ParameterExpression parameter = Expression.Parameter(typeof(T), "item");
            Expression member = PocoFilterExpressionBuilder.Member(parameter, clause.Path);
            LambdaExpression keySelector = Expression.Lambda(member, parameter);
            ordering.Add((keySelector, clause.Direction));
        }
        return this;
    }

    private QueryPlan<T> AddOrdering<TKey>(Expression<Func<T, TKey>> keySelector, SortDirection direction)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ordering.Add((keySelector, direction));
        return this;
    }

    // ─── Cursor (keyset) pagination ──────────────────────────────────────────

    /// <summary>
    /// Registers the entity's stable identity key (typically its primary key). This key is the
    /// default sort order when no <see cref="OrderBy{TKey}"/> has been specified, and is always
    /// appended as the final tie-breaker after any explicit ordering — guaranteeing a total,
    /// deterministic order, which cursor pagination requires to be well-defined. User-supplied
    /// ordering always takes precedence as the primary sort; this key only breaks ties.
    /// </summary>
    /// <remarks>
    /// Prefer non-nullable keys/sort columns for cursor pagination. Seeking past a row whose sort
    /// value is <c>null</c> is not supported: database engines disagree on whether <c>NULL</c> sorts
    /// first or last, so there is no portable seek predicate for it. Filter out nulls, or supply a
    /// non-nullable substitute column, if a sort column can be null.
    /// </remarks>
    public QueryPlan<T> UseKey<TKey>(Expression<Func<T, TKey>> keySelector)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        key = keySelector;
        return this;
    }

    /// <summary>
    /// Supplies the opaque cursor token returned as <see cref="CursorPage{T}.NextCursor"/>
    /// from a previous page, to seek directly to the next page without an <c>OFFSET</c> scan. Pass
    /// <c>null</c> (or omit the call) to request the first page.
    /// </summary>
    /// <remarks>
    /// Requires <see cref="UseKey{TKey}"/> to have been called, and cannot be combined with
    /// <see cref="SkipItems"/>/offset page (offset paging) — the two strategies are mutually
    /// exclusive. The cursor is not encrypted; it only encodes the current sort keys' values for the
    /// last row of the previous page, so it must not be relied on as a security boundary.
    /// </remarks>
    public QueryPlan<T> AfterCursor(string? cursor)
    {
        cursorToken = cursor;
        return this;
    }

    /// <summary>
    /// Builds the opaque cursor token that resumes immediately after <paramref name="lastItem"/>,
    /// using the currently-registered sort order (see <see cref="UseKey{TKey}"/>). Execution
    /// extensions call this once per page to compute <see cref="CursorPage{T}.NextCursor"/>.
    /// </summary>
    public string BuildCursor(T lastItem)
    {
        ArgumentNullException.ThrowIfNull(lastItem);
        if (key is null) throw new InvalidOperationException($"Cursor pagination requires {nameof(UseKey)}(...) to establish a stable sort/tie-breaker key.");

        return codec.Value.Encode(lastItem);
    }

    /// <summary>
    /// Executes cursor (keyset) pagination against any <see cref="IQueryable{T}"/> provider: seeks
    /// directly past the supplied cursor (see <see cref="AfterCursor"/>) instead of using
    /// <c>OFFSET</c>, avoiding discarded offset rows and preserving the potential throughput
    /// benefit over offset paging. Requests one extra row to detect whether a further page exists.
    /// </summary>
    public CursorPage<T> ToCursorPage(int pageSize)
    {
        if (pageSize is < 1 or int.MaxValue) throw new ArgumentOutOfRangeException(nameof(pageSize), pageSize, "Page size must be 1 or greater.");

        List<T> rows = BuildCursorQueryable(pageSize + 1).ToList();
        bool hasMore = rows.Count > pageSize;
        if (hasMore) rows.RemoveAt(rows.Count - 1);
        string? nextCursor = hasMore ? BuildCursor(rows[^1]) : null;
        return new CursorPage<T>(rows, nextCursor);
    }

    /// <summary>
    /// Builds filter + seek predicate (if a cursor was supplied) + ordering, and applies
    /// <paramref name="take"/> as the lookahead limit. Internal so execution
    /// extensions in EF Core can layer provider-specific
    /// concerns (<c>AsNoTracking</c>, <c>Include</c>, async execution) on top without duplicating
    /// the seek-predicate logic.
    /// </summary>
    internal IQueryable<T> BuildCursorQueryable(int take)
    {
        if (key is null) throw new InvalidOperationException($"Cursor pagination requires {nameof(UseKey)}(...) to establish a stable sort/tie-breaker key.");
        if (skip is not null || this.take is not null) throw new InvalidOperationException("Cannot combine cursor pages with offset or limit.");
        ValidatePage(take - 1);
        _ = codec.Value;
        return ToUnpagedQueryable().Take(take);
    }

    private static BinaryExpression Compare(Expression member, Expression value, SortDirection direction)
    {
        Type type = member.Type;
        if (type == typeof(string) || type == typeof(Guid) || type == typeof(double) || type == typeof(float))
        {
            // CompareTo uses the same order as LINQ for floating-point keys, including NaN ties.
            member = type == typeof(string)
                ? Expression.Call(typeof(string), nameof(string.Compare), Type.EmptyTypes, member, value)
                : Expression.Call(member, nameof(IComparable.CompareTo), Type.EmptyTypes, value);
            value = Expression.Constant(0);
        }
        else if (member.Type.IsEnum)
        {
            Type underlying = Enum.GetUnderlyingType(type);
            member = Expression.Convert(member, underlying);
            value = Expression.Convert(value, underlying);
        }
        return direction == SortDirection.Ascending ? Expression.GreaterThan(member, value) : Expression.LessThan(member, value);
    }

    private static Expression<Func<T, bool>> BuildSeekPredicate(
        IReadOnlyList<(LambdaExpression KeySelector, SortDirection Direction)> effective, object[] values)
    {
        ParameterExpression parameter = Expression.Parameter(typeof(T), "item");
        Expression[] members = new Expression[effective.Count];
        Expression[] constants = new Expression[effective.Count];
        for (int i = 0; i < effective.Count; i++)
        {
            Expression member = ParameterRebinder.Rebind(effective[i].KeySelector.Body, effective[i].KeySelector.Parameters[0], parameter);
            members[i] = member;
            constants[i] = PocoFilterExpressionBuilder.Capture(values[i], member.Type);
        }

        // A > a || (A == a && (B > b || (B == b && C > c))) grows linearly in the number of keys.
        Expression seek = Compare(members[^1], constants[^1], effective[^1].Direction);
        for (int i = effective.Count - 2; i >= 0; i--)
        {
            BinaryExpression comparison = Compare(members[i], constants[i], effective[i].Direction);
            // Use the ordering comparison for ties as well, including culture-sensitive strings.
            Expression tie = Expression.AndAlso(Expression.Equal(comparison.Left, comparison.Right), seek);
            seek = Expression.OrElse(comparison, tie);
        }
        return Expression.Lambda<Func<T, bool>>(seek, parameter);
    }

    /// <summary>
    /// Gets the ordering actually applied at execution time: the user-supplied ordering
    /// with the registered <see cref="UseKey{TKey}"/> key appended as a final tie-breaker (or, if no
    /// ordering was supplied at all, the key alone). Returns ordering unchanged if no
    /// key was registered, preserving prior behavior for callers that never opt into keys/cursors.
    /// </summary>
    private IReadOnlyList<(LambdaExpression KeySelector, SortDirection Direction)> EffectiveOrdering()
    {
        if (key is null) return ordering;
        if (ordering.Count == 0) return [(key, SortDirection.Ascending)];
        return [.. ordering, (key, SortDirection.Ascending)];
    }

    // ─── Paging ──────────────────────────────────────────────────────────────

    /// <summary>Skips the given number of items.</summary>
    public QueryPlan<T> SkipItems(int count)
    {
        if (count < 0) throw new ArgumentOutOfRangeException(nameof(count), count, "Skip count must be non-negative.");
        skip = count;
        return this;
    }

    /// <summary>Limits the result to the given number of items.</summary>
    public QueryPlan<T> TakeItems(int count)
    {
        if (count < 0) throw new ArgumentOutOfRangeException(nameof(count), count, "Take count must be non-negative.");
        take = count;
        return this;
    }

    // ─── Eager loading ───────────────────────────────────────────────────────

    /// <summary>
    /// Registers a navigation property to eagerly load. Recorded as a typed expression so the
    /// executing provider (e.g. EF Core) can translate it with full compile-time safety; this
    /// package itself never interprets the path.
    /// </summary>
    public QueryPlan<T> Include<TProperty>(Expression<Func<T, TProperty>> navigationPath)
    {
        ArgumentNullException.ThrowIfNull(navigationPath);
        includes.Add(navigationPath);
        return this;
    }

    // ─── Materialization ─────────────────────────────────────────────────────

    /// <summary>
    /// Builds the composed <see cref="IQueryable{T}"/>: filter, then sort, then paging. Does not
    /// apply <see cref="Includes"/> — those are provider-specific and applied by an execution
    /// extension (see remarks on <see cref="QueryPlan{T}"/>).
    /// </summary>
    public IQueryable<T> ToQueryable()
    {
        if (skip is > 0 && ordering.Count == 0 && key is null)
            throw new InvalidOperationException("Pagination requires explicit ordering.");
        if (take.HasValue) ValidatePage(take.Value);
        IQueryable<T> query = ToUnpagedQueryable();
        if (skip is > 0) query = query.Skip(skip.Value);
        if (take is >= 0) query = query.Take(take.Value);
        return query;
    }

    /// <summary>
    /// Builds the composed <see cref="IQueryable{T}"/> with the filter and sort applied but without
    /// paging — used by execution extensions to compute an accurate total count.
    /// </summary>
    public IQueryable<T> ToUnpagedQueryable()
    {
        IQueryable<T> query = filter is null ? source : source.Where(filter.Build());
        if (Distinct) query = query.Distinct();
        var effective = EffectiveOrdering();
        if (cursorToken is not null)
        {
            if (key is null || skip is not null) throw new InvalidOperationException("A cursor requires a stable key and cannot use offset paging.");
            query = query.Where(BuildSeekPredicate(effective, codec.Value.Decode(cursorToken)));
        }
        return ApplyOrdering(query, effective);
    }

    /// <summary>Applies the registered ordering sequence to the supplied query.</summary>
    /// <param name="query">The query to order.</param>
    /// <param name="ordering">The ordered list of key selectors and directions to apply.</param>
    /// <returns>The ordered query.</returns>
    private static IQueryable<T> ApplyOrdering(IQueryable<T> query, IReadOnlyList<(LambdaExpression KeySelector, SortDirection Direction)> ordering)
    {
        if (ordering.Count == 0) return query;

        IOrderedQueryable<T>? ordered = null;
        for (int i = 0; i < ordering.Count; i++)
        {
            (LambdaExpression keySelector, SortDirection direction) = ordering[i];
            ordered = i == 0
                ? ApplyOrderBy(query, keySelector, direction)
                : ApplyThenBy(ordered!, keySelector, direction);
        }
        return ordered!;
    }

    /// <summary>Applies the initial <c>OrderBy</c> or <c>OrderByDescending</c> call for a sort key.</summary>
    /// <param name="query">The query to order.</param>
    /// <param name="keySelector">The sort-key selector.</param>
    /// <param name="direction">The requested sort direction.</param>
    /// <returns>The ordered query.</returns>
    private static IOrderedQueryable<T> ApplyOrderBy(IQueryable<T> query, LambdaExpression keySelector, SortDirection direction) =>
        Invoke(query, direction == SortDirection.Ascending ? "OrderBy" : "OrderByDescending", keySelector);

    /// <summary>Applies a subsequent <c>ThenBy</c> or <c>ThenByDescending</c> call for a tie-breaker key.</summary>
    /// <param name="query">The already-ordered query.</param>
    /// <param name="keySelector">The tie-breaker key selector.</param>
    /// <param name="direction">The requested sort direction.</param>
    /// <returns>The ordered query with the additional key applied.</returns>
    private static IOrderedQueryable<T> ApplyThenBy(IOrderedQueryable<T> query, LambdaExpression keySelector, SortDirection direction) =>
        Invoke(query, direction == SortDirection.Ascending ? "ThenBy" : "ThenByDescending", keySelector);

    /// <summary>Invokes the matching <see cref="Queryable"/> ordering method for a runtime key type.</summary>
    /// <param name="query">The query instance to pass to the LINQ operator.</param>
    /// <param name="methodName">The <see cref="Queryable"/> ordering method name to invoke.</param>
    /// <param name="keySelector">The key selector expression supplying the sort key.</param>
    /// <returns>The ordered query returned by the invoked LINQ operator.</returns>
    private static IOrderedQueryable<T> Invoke(IQueryable<T> query, string methodName, LambdaExpression keySelector)
    {
        MethodCallExpression call = Expression.Call(typeof(Queryable), methodName, [typeof(T), keySelector.ReturnType],
            query.Expression, Expression.Quote(keySelector));
        return (IOrderedQueryable<T>)query.Provider.CreateQuery<T>(call);
    }
}
