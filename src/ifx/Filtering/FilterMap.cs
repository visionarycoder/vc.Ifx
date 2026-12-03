using System.Linq.Expressions;
using vc.Ifx.Querying;

namespace vc.Ifx.Filtering;

/// <summary>Explicit bindings from public contract paths to Access-owned expressions.</summary>
public sealed class FilterMap<TContract, TEntity>
{
    private readonly Dictionary<string, LambdaExpression> bindings;

    private FilterMap(Dictionary<string, LambdaExpression> bindings) => this.bindings = bindings;

    public static Builder Create() => new();

    public sealed class Builder
    {
        private readonly Dictionary<string, LambdaExpression> bindings = new(StringComparer.OrdinalIgnoreCase);

        public Builder Map<V>(Expression<Func<TContract, V>> path, Expression<Func<TEntity, V>> selector)
        {
            ArgumentNullException.ThrowIfNull(path);
            ArgumentNullException.ThrowIfNull(selector);
            string name = ExpressionToFilterNode.GetPath(path.Body, path.Parameters[0])
                ?? throw new ArgumentException("A contract member is required.", nameof(path));
            bindings.Add(name, selector);
            return this;
        }

        public FilterMap<TContract, TEntity> Build() => new(new(bindings, bindings.Comparer));
    }

    public Expression<Func<TEntity, bool>> Translate(FilterSpec<TContract> filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var entity = Expression.Parameter(typeof(TEntity), "entity");
        var visitor = new Visitor(bindings, filter.Predicate.Parameters[0], entity);
        return Expression.Lambda<Func<TEntity, bool>>(visitor.Visit(filter.Predicate.Body), entity);
    }

    private sealed class Visitor(Dictionary<string, LambdaExpression> bindings, ParameterExpression source, ParameterExpression target)
        : ExpressionVisitor
    {
        protected override Expression VisitMember(MemberExpression node) =>
            ExpressionToFilterNode.GetPath(node, source) is string path ? Resolve(path) : base.VisitMember(node);

        protected override Expression VisitParameter(ParameterExpression node) => node == source ? Resolve("$") : node;

        private Expression Resolve(string path)
        {
            if (!bindings.TryGetValue(path, out var selector)) throw new ArgumentException($"Unmapped filter path '{path}'.");
            return ParameterRebinder.Rebind(selector.Body, selector.Parameters[0], target);
        }
    }
}
