namespace vc.Ifx.Temporal;

/// <summary>Provides the twelve calendar months and their aliases.</summary>
public static class Months
{
    public static Month Unknown { get; } = new(0, nameof(Unknown), "Unk");
    public static Month Empty => Unknown;

    public static Month January { get; } = new(1, nameof(January), nameof(Jan));
    public static Month February { get; } = new(2, nameof(February), nameof(Feb));
    public static Month March { get; } = new(3, nameof(March), nameof(Mar));
    public static Month April { get; } = new(4, nameof(April), nameof(Apr));
    public static Month May { get; } = new(5, nameof(May), nameof(May));
    public static Month June { get; } = new(6, nameof(June), nameof(Jun));
    public static Month July { get; } = new(7, nameof(July), nameof(Jul));
    public static Month August { get; } = new(8, nameof(August), nameof(Aug));
    public static Month September { get; } = new(9, nameof(September), nameof(Sep));
    public static Month October { get; } = new(10, nameof(October), nameof(Oct));
    public static Month November { get; } = new(11, nameof(November), nameof(Nov));
    public static Month December { get; } = new(12, nameof(December), nameof(Dec));

    public static Month Jan => January;
    public static Month Feb => February;
    public static Month Mar => March;
    public static Month Apr => April;
    public static Month Jun => June;
    public static Month Jul => July;
    public static Month Aug => August;
    public static Month Sep => September;
    public static Month Oct => October;
    public static Month Nov => November;
    public static Month Dec => December;

    /// <summary>Gets the calendar months in ordinal order.</summary>
    public static IReadOnlyList<Month> All { get; } = Array.AsReadOnly<Month>(
        [January, February, March, April, May, June, July, August, September, October, November, December]);

    /// <summary>Gets the month for an ordinal from zero through twelve.</summary>
    public static Month FromOrdinal(int ordinal)
    {
        if (ordinal < 0 || ordinal > All.Count)
            throw new ArgumentOutOfRangeException(nameof(ordinal), "Ordinal must be between 0 and 13 (upper bound exclusive).");

        return ordinal == 0 ? Unknown : All[ordinal - 1];
    }

    /// <summary>Gets the month for an exact full or abbreviated name.</summary>
    public static Month FromName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (name == Unknown.Name || name == Unknown.Abbreviation)
            return Unknown;

        foreach (var month in All)
        {
            if (name == month.Name || name == month.Abbreviation)
                return month;
        }

        throw new ArgumentOutOfRangeException(nameof(name), $"Name is not a valid month name: {name}");
    }
}
