using System.Linq.Expressions;
using System.Text.Json;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Ifx.Filtering;

/// <summary>Per-operation allowlist and limits for incoming filters and page sizes.</summary>
public sealed class FilterPolicy<T>
{
    private readonly Dictionary<string, FilterOperation[]> allowed;
    private readonly int maxDepth, maxConditions, maxMembership, maxPageSize;

    private FilterPolicy(Dictionary<string, FilterOperation[]> paths, int depth, int count, int membership, int pageSize)
    {
        allowed = new(paths, paths.Comparer);
        (maxDepth, maxConditions, maxMembership, maxPageSize) = (depth, count, membership, pageSize);
    }

    public static Builder Create() => new();

    public sealed class Builder
    {
        private readonly Dictionary<string, FilterOperation[]> paths = new(StringComparer.OrdinalIgnoreCase);
        private int depth = 16, count = 100, membership = 1000, pageSize = 500;

        public Builder Allow<V>(Expression<Func<T, V>> member, params FilterOperation[] operations)
        {
            ArgumentNullException.ThrowIfNull(member);
            return Allow(ExpressionToFilterNode.GetPath(member.Body, member.Parameters[0])
                ?? throw new ArgumentException("A member path is required.", nameof(member)), operations);
        }

        public Builder Allow(string path, params FilterOperation[] operations)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);
            ArgumentNullException.ThrowIfNull(operations);
            if (operations.Any(op => !Enum.IsDefined(op))) throw new ArgumentException("Invalid operation.", nameof(operations));
            paths.Add(path, [.. operations]);
            return this;
        }

        public Builder MaxDepth(int value) { depth = Positive(value); return this; }

        public Builder MaxConditions(int value) { count = Positive(value); return this; }

        public Builder MaxMembershipValues(int value) { membership = Positive(value); return this; }

        public Builder MaxPageSize(int value) { pageSize = Positive(value); return this; }

        private static int Positive(int value) { ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value); return value; }

        public FilterPolicy<T> Build() => new(paths, depth, count, membership, pageSize);
    }

    public ComponentResponse Validate(FilterSpec<T> filter, int? pageSize = null)
    {
        ArgumentNullException.ThrowIfNull(filter);
        int count = 0;
        string? error = pageSize is <= 0 || pageSize > maxPageSize ? "Invalid page size." : Visit(filter.ToFilterNode(), "", 1);
        return error is null ? new(true) : new(false, new ErrorCollection(
            [new Error("InvalidFilter", new("IFX_FILTER"), error, IsRecoverableError.Yes)]));

        string? Check(string path, FilterOperation op) =>
            allowed.TryGetValue(path, out var operations) && (operations.Length == 0 || operations.Contains(op))
                ? null : $"Operation '{op}' is not allowed on '{path}'.";

        string? Visit(FilterNode node, string prefix, int depth)
        {
            if (depth > maxDepth) return "Filter depth exceeded.";
            if (node is FilterGroup group)
            {
                foreach (var child in group.Children)
                    if (Visit(child, prefix, depth + 1) is string reason) return reason;
                return null;
            }
            if (node is FilterNegation negation) return Visit(negation.Operand, prefix, depth + 1);
            if (++count > maxConditions) return "Condition limit exceeded.";
            switch (node)
            {
                case FilterCondition condition:
                    if (condition.Operator == FilterOperation.In && JsonSerializer.Deserialize<string?[]>(condition.Value!)!.Length > maxMembership)
                        return "Membership limit exceeded.";
                    return Check(prefix + condition.Path, condition.Operator);
                case FilterMemberComparison pair:
                    return Check(prefix + pair.Path, pair.Operator) ?? Check(prefix + pair.OtherPath, pair.Operator);
                case FilterCollectionCondition collection:
                    string path = prefix + collection.Path;
                    return Check(path, collection.Operator) ?? (collection.Predicate is null ? null : Visit(collection.Predicate, path + ".", depth + 1));
                case FilterConstant: return null;
                default: return "Unknown filter node.";
            }
        }
    }

    internal int PageLimit => maxPageSize;

    internal void EnsureAllowed(FilterSpec<T> filter)
    {
        var result = Validate(filter);
        if (!result.Success) throw new ArgumentException(result.ErrorsCollection.First().Description, nameof(filter));
    }
}
