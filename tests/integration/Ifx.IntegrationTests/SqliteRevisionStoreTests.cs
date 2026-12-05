using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using vc.Ifx.Storage.Sqlite;

namespace vc.Ifx.IntegrationTests;

[TestClass]
public sealed class SqliteRevisionStoreTests
{
    [TestMethod]
    public void RestartAfterDeliveryReusesDestinationRevisionAndConfirmsVerifiedContent()
    {
        var workspace = Directory.CreateTempSubdirectory("ifx-publication-");
        try
        {
            string settings = new SqliteConnectionStringBuilder
            {
                DataSource = Path.Combine(workspace.FullName, "journal.db"),
                Pooling = false
            }.ToString();
            string destination = Directory.CreateDirectory(Path.Combine(workspace.FullName, "destination")).FullName;
            RecordRevision original;
            using (var connection = new SqliteConnection(settings))
            {
                connection.Open();
                var journal = new SqliteRevisionStore(connection);
                journal.Initialize();
                original = journal.Commit("stream", 0, "request", "delivered content");
                using var legacySchema = connection.CreateCommand();
                legacySchema.CommandText = "DROP TABLE IfxPublicationEvidence";
                legacySchema.ExecuteNonQuery();
                Deliver(journal.NextPublication()!, destination);
                // Stop the host after delivery and before it can record confirmation.
            }

            using var reopened = new SqliteConnection(settings);
            reopened.Open();
            var restored = new SqliteRevisionStore(reopened);
            restored.Initialize();
            Assert.IsNull(restored.ReadPublicationRevision(original.RequestId));
            var replay = restored.NextPublication()!;
            Assert.AreEqual(original, replay);
            Assert.AreEqual(original, restored.Commit("stream", 0, original.RequestId, original.Content));

            string destinationRevision = Deliver(replay, destination);
            string digest = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(destination, destinationRevision))));
            Assert.AreEqual(original.Sha256, digest);
            restored.ConfirmPublication(replay.RequestId, destinationRevision, digest);
            restored.ConfirmPublication(replay.RequestId, destinationRevision, digest);
            Assert.AreEqual(destinationRevision, restored.ReadPublicationRevision(replay.RequestId));
            Assert.IsNull(restored.NextPublication());
            CollectionAssert.AreEqual(new[] { destinationRevision }, Directory.GetFiles(destination).Select(Path.GetFileName).ToArray());
        }
        finally
        {
            workspace.Delete(recursive: true);
        }
    }

    private static string Deliver(RecordRevision receipt, string destination)
    {
        string revision = receipt.RequestId + ".revision";
        string path = Path.Combine(destination, revision);
        if (!File.Exists(path))
        {
            using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
            output.Write(Encoding.UTF8.GetBytes(receipt.Content));
            output.Flush(flushToDisk: true);
        }

        return revision;
    }

    [TestMethod]
    public void GuardedCommitFencesStaleOwnersAcrossConnections()
    {
        using var first = new SqliteConnection("Data Source=guarded-revisions;Mode=Memory;Cache=Shared;Pooling=False");
        first.Open();
        using var second = new SqliteConnection(first.ConnectionString);
        second.Open();
        var store = new SqliteRevisionStore(first);
        store.Initialize();
        var successor = new SqliteRevisionStore(second);
        Assert.AreEqual(0, store.ReadFence("authority"));
        Assert.AreEqual(1, store.AdvanceFence("authority", 0));
        Assert.Throws<DBConcurrencyException>(() => successor.AdvanceFence("authority", 0));
        Assert.IsNull(store.NextPublication());
        var receipt = store.CommitIfCurrent("authority", 1, "work", 0, "request-a", "accepted");
        Assert.AreEqual(receipt, store.CommitIfCurrent("authority", 1, "work", 0, "request-a", "accepted"));

        Assert.AreEqual(2, successor.AdvanceFence("authority", 1));
        Assert.AreEqual(2, store.ReadFence("authority"));
        Assert.AreEqual(receipt, successor.NextPublication());
        Assert.Throws<DBConcurrencyException>(() =>
            store.CommitIfCurrent("authority", 1, "work", 0, "request-a", "accepted"));
        Assert.Throws<DBConcurrencyException>(() =>
            store.CommitIfCurrent("authority", 1, "work", 1, "request-b", "stale"));
        Assert.Throws<DBConcurrencyException>(() =>
            store.CommitIfCurrent("missing", 1, "work", 1, "request-b", "missing"));
        Assert.AreEqual(receipt, successor.Receipt("request-a"));
        Assert.IsNull(successor.Receipt("request-b"));
        Assert.AreEqual(2, successor.CommitIfCurrent("authority", 2, "work", 1, "request-b", "accepted").Revision);
    }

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
            Assert.IsNull(journal.ReadPublicationRevision("a"));
            Assert.AreEqual(2, journal.ReadHistory("item").Count);
            Assert.AreEqual("one", journal.ReadHistory("item")[0].Content);
            Assert.AreEqual("two", journal.ReadHistory("item")[1].Content);
            Assert.AreEqual(0, journal.ReadHistory("unknown").Count);
        }
        finally { File.Delete(file); }
    }

    [TestMethod]
    public void PublicationEvidenceIsOrderedAtomicAndPersistent()
    {
        string file = Path.GetTempFileName();
        try
        {
            string settings = new SqliteConnectionStringBuilder { DataSource = file, Pooling = false }.ToString();
            using (var connection = new SqliteConnection(settings))
            {
                connection.Open();
                var journal = new SqliteRevisionStore(connection);
                journal.Initialize();
                var first = journal.Commit("agent/sa", 0, "one", "first");
                var second = journal.Commit("agent/sa", 1, "two", "second");
                Assert.Throws<ArgumentException>(() => journal.ConfirmPublication("", "commit", first.Sha256));
                Assert.Throws<ArgumentException>(() => journal.ConfirmPublication("one", "", first.Sha256));
                Assert.Throws<ArgumentException>(() => journal.ConfirmPublication("one", "commit", ""));
                Assert.Throws<ArgumentException>(() => journal.ReadPublicationRevision(""));
                Assert.Throws<ArgumentException>(() => journal.ReadHistory(""));
                Assert.Throws<InvalidOperationException>(() => journal.ConfirmPublication("missing", "commit", first.Sha256));
                Assert.Throws<InvalidDataException>(() => journal.ConfirmPublication("one", "commit", second.Sha256));
                Assert.Throws<InvalidOperationException>(() => journal.ConfirmPublication("two", "commit", second.Sha256));
                Assert.IsNull(journal.ReadPublicationRevision("one"));
                Assert.IsNull(journal.ReadPublicationRevision("two"));
                Assert.AreEqual("one", journal.NextPublication()!.RequestId);
                journal.ConfirmPublication("one", "commit-1", first.Sha256);
                journal.ConfirmPublication("one", "commit-1", first.Sha256);
                Assert.Throws<InvalidOperationException>(() => journal.ConfirmPublication("one", "commit-2", first.Sha256));
                Assert.AreEqual("two", journal.NextPublication()!.RequestId);
            }

            using var reopened = new SqliteConnection(settings);
            reopened.Open();
            var restored = new SqliteRevisionStore(reopened);
            restored.Initialize();
            Assert.AreEqual("commit-1", restored.ReadPublicationRevision("one"));
            Assert.IsNull(restored.ReadPublicationRevision("two"));
            var pending = restored.NextPublication()!;
            Assert.AreEqual("two", pending.RequestId);
            restored.ConfirmPublication("two");
            Assert.IsNull(restored.ReadPublicationRevision("two"));
            restored.ConfirmPublication("two", "commit-2", pending.Sha256);
            Assert.AreEqual("commit-2", restored.ReadPublicationRevision("two"));
            Assert.IsNull(restored.NextPublication());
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
        Assert.Throws<InvalidDataException>(() => store.ReadHistory("work"));
    }
}
