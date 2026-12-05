namespace vc.Ifx.Temporal;

/// <summary>Represents the data for a calendar month.</summary>
public sealed class Month
{
    public string Name { get; }
    public string Abbreviation { get; }
    public string Abbrv => Abbreviation;
    public int Ordinal { get; }
    public int Index => Ordinal - 1;

    internal Month(int ordinal, string name, string abbreviation)
    {
        Ordinal = ordinal;
        Name = name;
        Abbreviation = abbreviation;
    }

    /// <summary>Restores a month from its persisted ordinal.</summary>
    [JsonConstructor]
    public Month(int ordinal) : this(Months.FromOrdinal(ordinal))
    {
    }

    private Month(Month month) : this(month.Ordinal, month.Name, month.Abbreviation)
    {
    }

    public override string ToString() => Name;
}
