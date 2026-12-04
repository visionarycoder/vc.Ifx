using Azure;
using Azure.Data.Tables;
using Azure.Data.Tables.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Runtime.CompilerServices;
using vc.Ifx.Storage.Table;

namespace vc.Ifx.UnitTests.Data.AzureTables;

internal static class TableFixture
{
    public static Response Raw => Mock.Of<Response>();

    public static AzureTableStorageOptions Options(bool create = false, bool concurrency = true, int batch = 100) => new()
    {
        TableName = "Entities",
        ConnectionString = "UseDevelopmentStorage=true",
        CreateTableIfNotExists = create,
        EnableOptimisticConcurrency = concurrency,
        MaxEntitiesPerBatch = batch,
        MaxEntitiesPerQuery = 7
    };

    public static AzureTableStorageProvider Provider(TableFake table, AzureTableStorageOptions? options = null) =>
        new(options ?? Options(), NullLogger<AzureTableStorageProvider>.Instance, new ServiceFake(table));

    public static TableEntity Entity(string row = "row", string partition = "partition") => new(partition, row) { ETag = new ETag("entity-tag"), ["Value"] = 42 };

    public static Page<T> Page<T>(IReadOnlyList<T> values, string? continuation = null) => global::Azure.Page<T>.FromValues(values, continuation, Raw);
}
