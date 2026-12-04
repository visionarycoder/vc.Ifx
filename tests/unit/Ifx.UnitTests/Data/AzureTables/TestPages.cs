using Azure;
using Azure.Data.Tables;
using Azure.Data.Tables.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Runtime.CompilerServices;
using vc.Ifx.Storage.Table;

namespace vc.Ifx.UnitTests.Data.AzureTables;

internal sealed class TestPages<T>(IEnumerable<Page<T>> pages) : AsyncPageable<T> where T : notnull
{
    public int Disposals { get; private set; }
    public CancellationToken Token { get; private set; }
    public Action? OnYield { get; init; }
    public Action? OnComplete { get; init; }
    public override async IAsyncEnumerable<Page<T>> AsPages(string? continuationToken = null, int? pageSizeHint = null)
    {
        foreach (var page in pages) yield return page;
        await Task.CompletedTask;
    }
    public override async IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
    {
        Token = cancellationToken;
        try
        {
            await foreach (var page in AsPages())
                foreach (var item in page.Values)
                {
                    OnYield?.Invoke();
                    yield return item;
                }
            OnComplete?.Invoke();
        }
        finally { Disposals++; }
    }
}
