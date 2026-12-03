namespace vc.Ifx.Filtering;

public sealed record FilterMemberComparison(string Path, FilterOperation Operator, string OtherPath) : FilterNode;
