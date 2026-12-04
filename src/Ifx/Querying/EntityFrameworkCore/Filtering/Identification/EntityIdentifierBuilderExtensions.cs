using vc.Ifx.Identification;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace vc.Ifx.Querying.EntityFrameworkCore.Filtering.Identification;

public static class EntityIdentifierBuilderExtensions
{
    public static PropertyBuilder<EntityIdentifier<TEntity, TKey>> UseEntityId<TEntity, TKey>(this PropertyBuilder<EntityIdentifier<TEntity, TKey>> builder)
        where TEntity : class
        where TKey : notnull
    {
        ArgumentNullException.ThrowIfNull(builder);
        var converter = new EntityIdentifierValueConverter<TEntity, TKey>();
        builder.HasConversion(converter);
        return builder;
    }
}
