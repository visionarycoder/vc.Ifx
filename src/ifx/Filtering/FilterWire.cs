using System.Linq.Expressions;
using System.Text.Json;
using vc.Ifx.Filtering.Poco;

namespace vc.Ifx.Filtering;

internal static class FilterWire
{
    private static string Name(FilterOperation op) => op switch
    {
        FilterOperation.Equals => "Equal",
        FilterOperation.NotEquals => "NotEqual",
        FilterOperation.GreaterOrEqual => "GreaterThanOrEqual",
        FilterOperation.LessOrEqual => "LessThanOrEqual",
        _ => op.ToString()
    };

    private static readonly Dictionary<string, FilterOperation> Operations = Enum.GetValues<FilterOperation>().ToDictionary(Name);

    private static Type Member(Type type, string path) => PocoFilterExpressionBuilder.Member(Expression.Parameter(type), path).Type;

    private static Type ValueType(Type type, string path, FilterOperation op)
    {
        Type member = Member(type, path);
        return op == FilterOperation.Contains && member != typeof(string) ? PocoFilterExpressionBuilder.ElementType(member) : member;
    }

    internal static FilterNode Read(JsonElement element, Type type, bool root = true)
    {
        var fields = element.EnumerateObject().ToDictionary(p => p.Name, p => p.Value);
        JsonElement Take(string key) => fields.Remove(key, out var value) ? value : throw new JsonException($"Missing '{key}'.");
        string Text(string key) => Take(key).GetString() ?? throw new JsonException($"Expected '{key}'.");
        if (root && Take("version").GetInt32() != 1) throw new JsonException("Unsupported filter version.");
        string name = Text("operator");
        FilterNode node;
        if (name is "And" or "Or")
        {
            var children = Take("conditions").EnumerateArray().Select(child => Read(child, type, false)).ToArray();
            if (children.Length == 0) throw new JsonException("Empty filter group.");
            node = new FilterGroup(name == "And" ? FilterCombination.And : FilterCombination.Or, children);
        }
        else if (name == "Not") node = new FilterNegation(Read(Take("condition"), type, false));
        else if (name == "Constant") node = new FilterConstant(Take("value").GetBoolean());
        else
        {
            if (!Operations.TryGetValue(name, out var op)) throw new JsonException("Unknown filter operator.");
            string path = Text("property");
            if (op is FilterOperation.Any or FilterOperation.All or FilterOperation.HasElements)
            {
                Type childType = PocoFilterExpressionBuilder.ElementType(Member(type, path));
                node = new FilterCollectionCondition(path, op, op == FilterOperation.HasElements ? null : Read(Take("condition"), childType, false));
            }
            else if (fields.ContainsKey("otherProperty")) node = new FilterMemberComparison(path, op, Text("otherProperty"));
            else
            {
                Type target = ValueType(type, path, op);
                string? value = op switch
                {
                    FilterOperation.In => JsonSerializer.Serialize(Take("values").EnumerateArray().Select(v => Scalar(v, target)).ToArray()),
                    FilterOperation.IsNullOrWhiteSpace => null,
                    _ => Scalar(Take("value"), target)
                };
                node = new FilterCondition(path, op, value);
            }
        }
        if (fields.Count != 0) throw new JsonException("Unexpected filter properties.");
        return node;
    }

    private static bool IsNumber(Type type) => !type.IsEnum && Type.GetTypeCode(type) is >= TypeCode.SByte and <= TypeCode.Decimal;

    private static string? Scalar(JsonElement element, Type type)
    {
        if (element.ValueKind == JsonValueKind.Null) return null;
        Type target = Nullable.GetUnderlyingType(type) ?? type;
        if (target == typeof(bool)) return element.GetBoolean().ToString();
        if (IsNumber(target))
        {
            if ((target == typeof(float) || target == typeof(double)) && element.ValueKind == JsonValueKind.String
                && element.GetString() is "NaN" or "Infinity" or "-Infinity") return element.GetString();
            if (element.ValueKind != JsonValueKind.Number) throw new JsonException("Expected a number.");
            return ExpressionToFilterNode.Format(element.Deserialize(target));
        }
        return element.GetString();
    }

    private static void WriteValue(Utf8JsonWriter writer, string? text, Type type)
    {
        Type target = Nullable.GetUnderlyingType(type) ?? type;
        object? value = PocoFilterExpressionBuilder.Parse(text, type);
        if (value is float f && !float.IsFinite(f) || value is double d && !double.IsFinite(d))
            writer.WriteStringValue(ExpressionToFilterNode.Format(value));
        else if (value is bool or null || IsNumber(target)) JsonSerializer.Serialize(writer, value);
        else writer.WriteStringValue(ExpressionToFilterNode.Format(value));
    }

    internal static void Write(Utf8JsonWriter writer, FilterNode node, Type type, bool root = true)
    {
        writer.WriteStartObject();
        if (root) writer.WriteNumber("version", 1);
        switch (node)
        {
            case FilterGroup group when group.Children.Count == 0:
                writer.WriteString("operator", "Constant");
                writer.WriteBoolean("value", group.Combination == FilterCombination.And);
                break;
            case FilterGroup group:
                writer.WriteString("operator", group.Combination.ToString());
                writer.WriteStartArray("conditions");
                foreach (var child in group.Children) Write(writer, child, type, false);
                writer.WriteEndArray();
                break;
            case FilterConstant constant:
                writer.WriteString("operator", "Constant");
                writer.WriteBoolean("value", constant.Value);
                break;
            case FilterNegation negation:
                writer.WriteString("operator", "Not");
                writer.WritePropertyName("condition");
                Write(writer, negation.Operand, type, false);
                break;
            case FilterMemberComparison pair:
                writer.WriteString("property", pair.Path);
                writer.WriteString("operator", Name(pair.Operator));
                writer.WriteString("otherProperty", pair.OtherPath);
                break;
            case FilterCollectionCondition collection:
                writer.WriteString("property", collection.Path);
                writer.WriteString("operator", Name(collection.Operator));
                if (collection.Predicate is not null)
                {
                    writer.WritePropertyName("condition");
                    Write(writer, collection.Predicate, PocoFilterExpressionBuilder.ElementType(Member(type, collection.Path)), false);
                }
                break;
            case FilterCondition condition:
                writer.WriteString("property", condition.Path);
                writer.WriteString("operator", Name(condition.Operator));
                Type target = ValueType(type, condition.Path, condition.Operator);
                if (condition.Operator == FilterOperation.In)
                {
                    writer.WriteStartArray("values");
                    foreach (string? item in JsonSerializer.Deserialize<string?[]>(condition.Value!)!) WriteValue(writer, item, target);
                    writer.WriteEndArray();
                }
                else if (condition.Operator != FilterOperation.IsNullOrWhiteSpace)
                {
                    writer.WritePropertyName("value");
                    WriteValue(writer, condition.Value, target);
                }
                break;
            default: throw new JsonException("Unsupported filter node.");
        }
        writer.WriteEndObject();
    }
}
