namespace vc.Ifx.Querying.Serialization;

// "And", "Or", "Not"
public sealed record CompositeFilter(string Operator, List<SerializedFilterNode> Children) : SerializedFilterNode;
