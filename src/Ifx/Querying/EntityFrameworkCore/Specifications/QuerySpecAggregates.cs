using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace vc.Ifx.Querying.EntityFrameworkCore.Specifications;

/// <summary>Typed provider aggregates over the composed query, including any page.</summary>
public static class QuerySpecAggregates
{
    public static Task<V> MinAsync<T, V>(this QuerySpec<T> spec, Expression<Func<T, V>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().MinAsync(selector, cancellationToken);

    public static Task<V> MaxAsync<T, V>(this QuerySpec<T> spec, Expression<Func<T, V>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().MaxAsync(selector, cancellationToken);

    public static Task<int> SumAsync<T>(this QuerySpec<T> spec, Expression<Func<T, int>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().SumAsync(selector, cancellationToken);

    public static Task<int?> SumAsync<T>(this QuerySpec<T> spec, Expression<Func<T, int?>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().SumAsync(selector, cancellationToken);

    public static Task<long> SumAsync<T>(this QuerySpec<T> spec, Expression<Func<T, long>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().SumAsync(selector, cancellationToken);

    public static Task<long?> SumAsync<T>(this QuerySpec<T> spec, Expression<Func<T, long?>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().SumAsync(selector, cancellationToken);

    public static Task<double> SumAsync<T>(this QuerySpec<T> spec, Expression<Func<T, double>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().SumAsync(selector, cancellationToken);

    public static Task<double?> SumAsync<T>(this QuerySpec<T> spec, Expression<Func<T, double?>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().SumAsync(selector, cancellationToken);

    public static Task<float> SumAsync<T>(this QuerySpec<T> spec, Expression<Func<T, float>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().SumAsync(selector, cancellationToken);

    public static Task<float?> SumAsync<T>(this QuerySpec<T> spec, Expression<Func<T, float?>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().SumAsync(selector, cancellationToken);

    public static Task<decimal> SumAsync<T>(this QuerySpec<T> spec, Expression<Func<T, decimal>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().SumAsync(selector, cancellationToken);

    public static Task<decimal?> SumAsync<T>(this QuerySpec<T> spec, Expression<Func<T, decimal?>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().SumAsync(selector, cancellationToken);

    public static Task<double> AverageAsync<T>(this QuerySpec<T> spec, Expression<Func<T, int>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().AverageAsync(selector, cancellationToken);

    public static Task<double?> AverageAsync<T>(this QuerySpec<T> spec, Expression<Func<T, int?>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().AverageAsync(selector, cancellationToken);

    public static Task<double> AverageAsync<T>(this QuerySpec<T> spec, Expression<Func<T, long>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().AverageAsync(selector, cancellationToken);

    public static Task<double?> AverageAsync<T>(this QuerySpec<T> spec, Expression<Func<T, long?>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().AverageAsync(selector, cancellationToken);

    public static Task<double> AverageAsync<T>(this QuerySpec<T> spec, Expression<Func<T, double>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().AverageAsync(selector, cancellationToken);

    public static Task<double?> AverageAsync<T>(this QuerySpec<T> spec, Expression<Func<T, double?>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().AverageAsync(selector, cancellationToken);

    public static Task<float> AverageAsync<T>(this QuerySpec<T> spec, Expression<Func<T, float>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().AverageAsync(selector, cancellationToken);

    public static Task<float?> AverageAsync<T>(this QuerySpec<T> spec, Expression<Func<T, float?>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().AverageAsync(selector, cancellationToken);

    public static Task<decimal> AverageAsync<T>(this QuerySpec<T> spec, Expression<Func<T, decimal>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().AverageAsync(selector, cancellationToken);

    public static Task<decimal?> AverageAsync<T>(this QuerySpec<T> spec, Expression<Func<T, decimal?>> selector, CancellationToken cancellationToken = default) =>
        spec.ToQueryable().AverageAsync(selector, cancellationToken);
}
