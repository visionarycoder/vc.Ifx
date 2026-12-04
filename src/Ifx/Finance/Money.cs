using vc.Ifx.Numerics;

namespace vc.Ifx.Finance;

/// <summary>A signed decimal amount and currency. No implicit rounding or currency conversion.</summary>
public sealed record Money : IPrimitiveValue<decimal>
{
    public decimal Amount { get; }
    public Currency Currency { get; }

    [JsonConstructor]
    public Money(decimal amount, Currency currency)
    {
        ArgumentNullException.ThrowIfNull(currency);
        Amount = amount;
        Currency = currency;
    }

    public Money(decimal amount, string currency) : this(amount, new Currency(NormalizeCurrency(currency))) { }

    [JsonIgnore]
    public decimal Value => Amount;
    [JsonIgnore]
    public Type ValueType => typeof(decimal);
    [JsonIgnore]
    public object BoxedValue => Amount;
    public static Money Create(decimal amount, string currency) => new(amount, currency);
    public static Money Zero(string currency) => new(0m, currency);
    public static explicit operator decimal(Money money) => money.Amount;

    public static Money Parse(string? text)
    {
        if (TryParse(text, out Money? money) && money is not null)
        {
            return money;
        }

        throw new FormatException("Invalid money value.");
    }

    /// <summary>
    /// Attempts to parse a monetary value from text formatted as <c>CUR amount</c>.
    /// </summary>
    /// <param name="text">The monetary value text.</param>
    /// <param name="money">The parsed monetary value when parsing succeeds.</param>
    /// <returns><see langword="true"/> when parsing succeeds; otherwise, <see langword="false"/>.</returns>
    public static bool TryParse(string? text, out Money? money)
    {
        money = null;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string[] parts = text.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 || !TryNormalizeCurrency(parts[0], out string currency) || !decimal.TryParse(parts[1], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount))
        {
            return false;
        }

        money = new Money(amount, currency);
        return true;
    }

    private static string NormalizeCurrency(string currency)
    {
        if (TryNormalizeCurrency(currency, out string normalized))
        {
            return normalized;
        }

        throw new ArgumentException("Currency value must be a three-letter code.", nameof(currency));
    }

    private static bool TryNormalizeCurrency(string? currency, out string normalized)
    {
        normalized = string.Empty;
        string? trimmed = currency?.Trim();
        if (trimmed is null || trimmed.Length != 3 || !trimmed.All(static c => char.IsAsciiLetter(c)))
        {
            return false;
        }

        normalized = trimmed.ToUpperInvariant();
        return true;
    }

    public Money Add(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return this + other;
    }

    public Money Subtract(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return this - other;
    }

    public static Money Zero(Currency currency) => new(0m, currency);

    public Money Round(int decimalPlaces, MidpointRounding rounding) =>
        new(decimal.Round(Amount, decimalPlaces, rounding), Currency);

    public Money Apply(Percentage percentage)
    {
        ArgumentNullException.ThrowIfNull(percentage);
        return new(percentage.ApplyTo(Amount), Currency);
    }

    public static Money operator +(Money left, Money right)
    {
        RequireSameCurrency(left, right);
        return new(left.Amount + right.Amount, left.Currency);
    }

    public static Money operator -(Money left, Money right)
    {
        RequireSameCurrency(left, right);
        return new(left.Amount - right.Amount, left.Currency);
    }

    public static Money operator *(Money money, decimal multiplier)
    {
        ArgumentNullException.ThrowIfNull(money);
        return new(money.Amount * multiplier, money.Currency);
    }

    public static Money operator *(decimal multiplier, Money money) => money * multiplier;

    public static Money operator /(Money money, decimal divisor)
    {
        ArgumentNullException.ThrowIfNull(money);
        return new(money.Amount / divisor, money.Currency);
    }

    private static void RequireSameCurrency(Money left, Money right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        if (left.Currency != right.Currency)
            throw new InvalidOperationException("Money values must use the same currency.");
    }

    public override string ToString() => $"{Currency.Code} {Amount.ToString(CultureInfo.InvariantCulture)}";
}
