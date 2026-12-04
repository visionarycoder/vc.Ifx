namespace vc.Ifx.Identification;

/// <summary>A nonempty GUID whose marker type identifies its domain.</summary>
public sealed record Identity<T> : IPrimitiveValue<Guid>
{
    public Guid Value { get; }
    Type IPrimitiveValue.ValueType => typeof(Guid);
    object IPrimitiveValue.BoxedValue => Value;

    [JsonConstructor]
    public Identity(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("Identity value cannot be empty.", nameof(value));
        Value = value;
    }

    public static Identity<T> Create(Guid value) => new(value);

    public static Identity<T> New() => new(Guid.CreateVersion7());

    public static Identity<T> NewRandom() => new(Guid.NewGuid());

    public static Identity<T> Parse(string? value) =>
        TryParse(value, out var identity) ? identity : throw new FormatException("Invalid identity value.");

    public static bool TryParse(string? value, [NotNullWhen(true)] out Identity<T>? result)
    {
        result = Guid.TryParse(value, out var id) && id != Guid.Empty ? new(id) : null;
        return result is not null;
    }

    public override string ToString() => Value.ToString("D");

    public static explicit operator Guid(Identity<T> value) => value.Value;

    public static explicit operator Identity<T>(Guid value) => new(value);
}
