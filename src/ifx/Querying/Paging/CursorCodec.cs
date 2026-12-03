using System.Text.Json;
using System.Linq.Expressions;
using vc.Ifx.Filtering;
using vc.Ifx.Filtering.Poco;

namespace vc.Ifx.Querying.Paging;

internal sealed class CursorCodec<T>
{
    private sealed record Token(int Version, string[] Order, string[] Values);
    private readonly string[] order;
    private readonly Lazy<Func<T, object?>[]> getters;
    private readonly Type[] types;

    internal CursorCodec(IReadOnlyList<(LambdaExpression KeySelector, SortDirection Direction)> keys)
    {
        types = keys.Select(k => k.KeySelector.ReturnType).ToArray();
        order = keys.Select(k =>
        {
            string path = ExpressionToFilterNode.GetPath(k.KeySelector.Body, k.KeySelector.Parameters[0])
                ?? throw new NotSupportedException("Cursor ordering requires a member path.");
            Type type = k.KeySelector.ReturnType;
            if (Nullable.GetUnderlyingType(type) != null || !(type == typeof(string) || type == typeof(Guid)
                || type == typeof(DateOnly) || type == typeof(TimeOnly) || type == typeof(DateTimeOffset)
                || type == typeof(TimeSpan) || Type.GetTypeCode(type) is >= TypeCode.SByte and <= TypeCode.DateTime))
                throw new NotSupportedException($"Unsupported cursor key type '{type}'.");
            return $"{path}:{type.FullName}:{k.Direction}";
        }).ToArray();
        getters = new(() => keys.Select(k => Expression.Lambda<Func<T, object?>>(
            Expression.Convert(k.KeySelector.Body, typeof(object)), k.KeySelector.Parameters).Compile()).ToArray());
    }

    internal string Encode(T item)
    {
        string[] values = getters.Value.Select(get => ExpressionToFilterNode.Format(get(item))
            ?? throw new InvalidOperationException("Cursor keys must be non-null.")).ToArray();
        return Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(new Token(1, order, values)));
    }

    internal object[] Decode(string token)
    {
        try
        {
            Token? data = JsonSerializer.Deserialize<Token>(Convert.FromBase64String(token));
            if (data is not { Version: 1, Order: not null, Values: not null } || !order.SequenceEqual(data.Order)
                || data.Values.Length != types.Length || data.Values.Any(x => x is null))
                throw new FormatException("Cursor version or ordering does not match the query.");
            return data.Values.Select((v, i) => PocoFilterExpressionBuilder.Parse(v, types[i])!).ToArray();
        }
        catch (Exception error) when (error is JsonException or OverflowException or ArgumentException)
        {
            throw new FormatException("Invalid cursor.", error);
        }
    }
}
