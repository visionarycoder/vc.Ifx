using Azure;
using Azure.Data.Tables;
using Azure.Data.Tables.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Runtime.CompilerServices;
using vc.Ifx.Storage.Table;

namespace vc.Ifx.UnitTests.Data.AzureTables;

internal sealed class ServiceFake(TableFake table) : TableServiceClient
{
    public bool ReturnNull { get; set; }
    public string? TableName { get; private set; }
    public string? Filter { get; private set; }
    public CancellationToken Token { get; private set; }
    public Exception? Failure { get; set; }
    public List<Page<TableItem>> Pages { get; } = [];
    public TestPages<TableItem>? AsyncPages { get; private set; }
    public Action? OnYield { get; set; }
    public Action? OnComplete { get; set; }
    public override TableClient GetTableClient(string tableName) { TableName = tableName; return ReturnNull ? null! : table; }
    public override Pageable<TableItem> Query(string? filter = null, int? maxPerPage = null, CancellationToken cancellationToken = default)
    {
        Filter = filter; Token = cancellationToken;
        if (Failure is not null) throw Failure;
        return Pageable<TableItem>.FromPages(Pages);
    }
    public override AsyncPageable<TableItem> QueryAsync(string? filter = null, int? maxPerPage = null, CancellationToken cancellationToken = default)
    {
        Filter = filter; Token = cancellationToken;
        if (Failure is not null) throw Failure;
        return AsyncPages = new TestPages<TableItem>(Pages) { OnYield = OnYield, OnComplete = OnComplete };
    }
}
