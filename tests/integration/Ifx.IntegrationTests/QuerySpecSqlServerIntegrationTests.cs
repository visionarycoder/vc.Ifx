using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using vc.Ifx.Filtering;
using vc.Ifx.Querying;
using vc.Ifx.Querying.EntityFrameworkCore.Specifications;

namespace vc.Ifx.IntegrationTests;

[TestClass]
public sealed class QuerySpecSqlServerIntegrationTests
{
    [TestMethod]
    public async Task SqlServerTranslatesPortableFiltersAndPagesAcrossTies()
    {
        string? connection = Environment.GetEnvironmentVariable("IFX_SQLSERVER_CONNECTION");
        var settings = new SqlConnectionStringBuilder(connection ?? "Server=localhost;Integrated Security=true")
        {
            InitialCatalog = $"IfxConformance{Guid.NewGuid():N}"
        };
        await using var database = new ConformanceContext(new DbContextOptionsBuilder<ConformanceContext>()
            .UseSqlServer(settings.ConnectionString).Options);

        var startDate = new DateOnly(2026, 1, 1);
        var filter = FilterSpec<Entry>.Create()
            .GreaterThanOrEqual(row => row.Amount, 100.25m)
            .GreaterThanOrEqual(row => row.Posted, startDate)
            .Contains(row => row.Reference, "%_")
            .Build();
        var received = JsonSerializer.Deserialize<FilterSpec<Entry>>(JsonSerializer.Serialize(filter))!;
        var query = QuerySpec<Entry>.For(database.Entries).Where(received)
            .OrderBy(row => row.Reference).UseKey(row => row.Id);
        string sql = query.Page(1, 2).ToQueryable().ToQueryString();
        StringAssert.Contains(sql, "WHERE");
        StringAssert.Contains(sql, "ORDER BY");
        StringAssert.Contains(sql, "FETCH NEXT");

        string cursor = query.BuildCursor(new Entry { Id = 2, Reference = "INV%_A" });
        string seekSql = query.AfterCursor(cursor).ToQueryable().ToQueryString();
        StringAssert.Contains(seekSql, "[Id] >");

        var byScore = QuerySpec<Entry>.For(database.Entries).OrderBy(row => row.Score).UseKey(row => row.Id);
        var afterScore = byScore.AfterCursor(byScore.BuildCursor(new Entry { Id = 2, Score = 0 }));
        StringAssert.Contains(afterScore.ToQueryable().ToQueryString(), "[Score]");

        if (connection is null)
            return; // The release workflow supplies the connection and exercises execution.

        await database.Database.EnsureCreatedAsync();
        try
        {
            database.Entries.AddRange(
                new Entry { Id = 1, Amount = 100.25m, Posted = startDate, Reference = "INV%_A" },
                new Entry { Id = 2, Amount = 100.26m, Posted = startDate, Reference = "INV%_A" },
                new Entry { Id = 3, Amount = 110.00m, Posted = startDate, Reference = "INV%_A" },
                new Entry { Id = 4, Amount = 100.24m, Posted = startDate, Reference = "INV%_A" },
                new Entry { Id = 5, Amount = 110.00m, Posted = startDate.AddDays(-1), Reference = "INV%_A" },
                new Entry { Id = 6, Amount = 110.00m, Posted = startDate, Reference = "INVXYA" },
                new Entry { Id = 7, Amount = 110.00m, Posted = startDate, Reference = null });
            await database.SaveChangesAsync();

            var first = await query.ToCursorPageAsync(2);
            Assert.IsNotNull(first.NextCursor);
            var second = await query.AfterCursor(first.NextCursor).ToCursorPageAsync(2);
            CollectionAssert.AreEqual(new[] { 100.25m, 100.26m }, first.Items.Select(row => row.Amount).ToArray());
            CollectionAssert.AreEqual(new[] { 110.00m }, second.Items.Select(row => row.Amount).ToArray());
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, first.Items.Concat(second.Items).Select(row => row.Id).ToArray());
            Assert.IsNull(second.NextCursor);

            var scorePage = await afterScore.ToCursorPageAsync(2);
            CollectionAssert.AreEqual(new[] { 3, 4 }, scorePage.Items.Select(row => row.Id).ToArray());
        }
        finally
        {
            await database.Database.EnsureDeletedAsync();
        }
    }

    private sealed class ConformanceContext(DbContextOptions<ConformanceContext> options) : DbContext(options)
    {
        public DbSet<Entry> Entries => Set<Entry>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entry>().Property(row => row.Id).ValueGeneratedNever();
            modelBuilder.Entity<Entry>().Property(row => row.Amount).HasPrecision(19, 2);
        }
    }

    private sealed class Entry
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public double Score { get; set; }
        public DateOnly Posted { get; set; }
        public string? Reference { get; set; }
    }
}
