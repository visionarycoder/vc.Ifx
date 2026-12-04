namespace vc.Ifx.Filtering;

/// <summary>Logical negation of a complete predicate.</summary>
public sealed record FilterNegation(FilterNode Operand) : FilterNode;
