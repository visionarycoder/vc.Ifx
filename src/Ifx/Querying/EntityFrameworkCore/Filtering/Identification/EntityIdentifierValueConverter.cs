using vc.Ifx.Identification;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace vc.Ifx.Querying.EntityFrameworkCore.Filtering.Identification;

public sealed class EntityIdentifierValueConverter<TEntity, TKey>()
    : ValueConverter<EntityIdentifier<TEntity, TKey>, TKey>(id => id.Value, v => new EntityIdentifier<TEntity, TKey>(v))
    where TEntity : class
    where TKey : notnull;
