using System.Text.Json;
using System.Text.Json.Serialization;

namespace vc.Ifx.Identification;

/// <summary>Serializes <see cref="Identity{TOwner}"/> values as scalar GUID strings.</summary>
public sealed class IdentityJsonConverterFactory : JsonConverterFactory
{
    /// <inheritdoc />
    public override bool CanConvert(Type typeToConvert)
    {
        ArgumentNullException.ThrowIfNull(typeToConvert);
        return typeToConvert.IsGenericType
            && typeToConvert.GetGenericTypeDefinition() == typeof(Identity<>)
            && !typeToConvert.ContainsGenericParameters;
    }

    /// <inheritdoc />
    public override JsonConverter CreateConverter(Type type, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (!CanConvert(type))
            throw new ArgumentException("A closed Identity type is required.", nameof(type));

        Type owner = type.GetGenericArguments()[0];
        Type converter = typeof(IdentityConverter<>).MakeGenericType(owner);
        return (JsonConverter)Activator.CreateInstance(converter)!;
    }

    private sealed class IdentityConverter<TOwner> : JsonConverter<Identity<TOwner>>
    {
        public override Identity<TOwner> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            Guid value = JsonSerializer.Deserialize<Guid>(ref reader, options);
            return Identity<TOwner>.Create(value);
        }

        public override void Write(Utf8JsonWriter writer, Identity<TOwner> value, JsonSerializerOptions options)
            => JsonSerializer.Serialize(writer, value.Value, options);
    }
}
