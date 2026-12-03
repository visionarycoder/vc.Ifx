using System.Text.Json;
using System.Text.Json.Serialization;

namespace vc.Ifx.Filtering;

/// <summary>Uses the existing FilterNode wire contract regardless of the enclosing DTO's naming policy.</summary>
internal sealed class FilterSpecJsonConverterFactory : JsonConverterFactory
{
    private static readonly JsonSerializerOptions Wire = new()
    {
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false
    };

    public override bool CanConvert(Type typeToConvert) =>
        typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(FilterSpec<>);

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) =>
        (JsonConverter)Activator.CreateInstance(typeof(Converter<>).MakeGenericType(typeToConvert.GenericTypeArguments))!;

    private sealed class Converter<T> : JsonConverter<FilterSpec<T>>
    {
        public override bool HandleNull => true;

        public override FilterSpec<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            try
            {
                FilterNode node = JsonSerializer.Deserialize<FilterNode>(ref reader, Wire)
                    ?? throw new JsonException("A filter must contain a predicate.");
                return FilterSpec<T>.FromFilterNode(node);
            }
            catch (Exception error) when (error is ArgumentException or InvalidOperationException or
                NotSupportedException or FormatException or OverflowException or InvalidCastException)
            {
                throw new JsonException("Invalid portable filter.", error);
            }
        }

        public override void Write(Utf8JsonWriter writer, FilterSpec<T> value, JsonSerializerOptions options)
        {
            if (value is null) throw new JsonException("A filter must contain a predicate.");
            JsonSerializer.Serialize(writer, value.ToFilterNode(), Wire);
        }
    }
}
