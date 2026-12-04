using System.Text.Json.Serialization;

namespace vc.Ifx.Filtering;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(FilterCondition), "condition")]
[JsonDerivedType(typeof(FilterGroup), "group")]
[JsonDerivedType(typeof(FilterCollectionCondition), "collection")]
[JsonDerivedType(typeof(FilterConstant), "constant")]
[JsonDerivedType(typeof(FilterNegation), "not")]
[JsonDerivedType(typeof(FilterMemberComparison), "members")]
public abstract record FilterNode;
