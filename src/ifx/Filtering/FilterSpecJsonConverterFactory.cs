using System.Text.Json;
using System.Text.Json.Serialization;

namespace vc.Ifx.Filtering;

/// <summary>Writes versioned filters and reads both current and legacy node payloads.</summary>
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
                using var document = JsonDocument.ParseValue(ref reader);
                JsonElement root = document.RootElement;
                FilterNode node = root.TryGetProperty("version", out _) ? FilterWire.Read(root, typeof(T))
                    : root.Deserialize<FilterNode>(Wire)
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
            FilterWire.Write(writer, value.ToFilterNode(), typeof(T));
        }
    }
}
