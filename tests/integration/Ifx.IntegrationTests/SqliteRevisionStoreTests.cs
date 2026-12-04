using System.Data;
using Microsoft.Data.Sqlite;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using vc.Ifx.Storage.Sqlite;

namespace vc.Ifx.IntegrationTests;

[TestClass]
public sealed class SqliteRevisionStoreTests
{
    [TestMethod]
    public void RestartPreservesHistoryReceiptsAndPublicationOrder()
    {
        string file = Path.GetTempFileName();
        try
        {
            string settings = new SqliteConnectionStringBuilder { DataSource = file, Pooling = false }.ToString();
            using (var connection = new SqliteConnection(settings))
            {
                connection.Open();
                var store = new SqliteRevisionStore(connection);
                store.Initialize();
                store.Commit("item", 0, "a", "one");
                store.Commit("item", 1, "b", "two");
            }

            using var reopened = new SqliteConnection(settings);
            reopened.Open();
            var journal = new SqliteRevisionStore(reopened);
            journal.Initialize();
            Assert.AreEqual(journal.Read("item", 1), journal.Commit("item", 0, "a", "one"));
            Assert.AreEqual(journal.Read("item"), journal.Receipt("b"));
            Assert.Throws<InvalidOperationException>(() => journal.Commit("other", 0, "a", "one"));
            Assert.Throws<InvalidOperationException>(() => journal.Commit("item", 0, "a", "changed"));
            Assert.Throws<DBConcurrencyException>(() => journal.Commit("item", 0, "c", "three"));
            Assert.IsNull(journal.Receipt("c"));
            Assert.Throws<InvalidOperationException>(() => journal.ConfirmPublication("b"));
            Assert.AreEqual("a", journal.NextPublication()!.RequestId);
            journal.ConfirmPublication("a");
            journal.ConfirmPublication("a");
            Assert.AreEqual("b", journal.NextPublication()!.RequestId);
            journal.ConfirmPublication("b");
            Assert.IsNull(journal.NextPublication());
        }
        finally { File.Delete(file); }
    }

    [TestMethod]
    public void IndependentWritersRejectStaleRevisionsAndCorruptedContent()
    {
        using var first = new SqliteConnection("Data Source=revision-test;Mode=Memory;Cache=Shared;Pooling=False");
        first.Open();
        using var second = new SqliteConnection(first.ConnectionString);
        second.Open();
        var store = new SqliteRevisionStore(first);
        store.Initialize();
        var competing = new SqliteRevisionStore(second);
        store.Commit("work", 0, "one", "assigned");
        long revision = competing.Read("work")!.Revision;
        store.Commit("work", revision, "two", "blocked");
        Assert.Throws<DBConcurrencyException>(() => competing.Commit("work", revision, "three", "complete"));
        using var command = second.CreateCommand();
        command.CommandText = "UPDATE IfxRevisions SET Content='different' WHERE Revision=2";
        command.ExecuteNonQuery();
        Assert.Throws<InvalidDataException>(() => store.Read("work"));
    }
}
