namespace vc.Ifx.Filtering;

/// <summary>A predicate that always evaluates to its Boolean value.</summary>
public sealed record FilterConstant(bool Value) : FilterNode;
