using System.Data;
using System.Data.Common;
using System.Security.Cryptography;
using System.Text;

namespace vc.Ifx.Storage.Sqlite;

/// <summary>SQLite journal and ordered publication queue. Supply an open connection per writer.</summary>
public sealed class SqliteRevisionStore(DbConnection connection)
{
    private readonly DbConnection connection = connection ?? throw new ArgumentNullException(nameof(connection));

    public void Initialize()
    {
        using var command = Command("""
            CREATE TABLE IF NOT EXISTS IfxRevisions (
                Sequence INTEGER PRIMARY KEY, Address TEXT NOT NULL, Revision INTEGER NOT NULL,
                RequestId TEXT UNIQUE NOT NULL, Content TEXT NOT NULL, Sha256 TEXT NOT NULL,
                Published INTEGER NOT NULL DEFAULT 0, UNIQUE(Address, Revision));
            CREATE INDEX IF NOT EXISTS IfxPending ON IfxRevisions(Sequence) WHERE Published=0;
            CREATE TABLE IF NOT EXISTS IfxPublicationEvidence (
                RequestId TEXT PRIMARY KEY NOT NULL, DestinationRevision TEXT NOT NULL);
            CREATE TABLE IF NOT EXISTS IfxRevisionFences (
                Address TEXT PRIMARY KEY NOT NULL, Generation INTEGER NOT NULL);
            """);
        command.ExecuteNonQuery();
    }

    public RecordRevision? Read(string address, long? revision = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(address);
        using var command = Command("""
            SELECT Address,Revision,RequestId,Content,Sha256 FROM IfxRevisions
            WHERE Address=@address AND (@revision IS NULL OR Revision=@revision) ORDER BY Revision DESC LIMIT 1
            """, null, ("address", address), ("revision", revision));
        return ReadOne(command);
    }

    /// <summary>Read and validate the immutable revisions for an address in ascending order.</summary>
    public IReadOnlyList<RecordRevision> ReadHistory(string address)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(address);
        using var command = Command("""
            SELECT Address,Revision,RequestId,Content,Sha256 FROM IfxRevisions
            WHERE Address=@address ORDER BY Revision
            """, null, ("address", address));
        using var reader = command.ExecuteReader();
        var history = new List<RecordRevision>();
        while (reader.Read()) history.Add(ReadCurrent(reader));
        return history;
    }

    public RecordRevision? Receipt(string requestId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requestId);
        using var command = ByRequest(requestId, null);
        return ReadOne(command);
    }

    /// <summary>Read the current host-local fence generation. An absent fence returns zero.</summary>
    public long ReadFence(string fenceAddress)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fenceAddress);
        return ReadFence(fenceAddress, null);
    }

    /// <summary>Advance a host-local fence by compare-and-swap. The host authorizes the handoff.</summary>
    public long AdvanceFence(string fenceAddress, long expectedGeneration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fenceAddress);
        ArgumentOutOfRangeException.ThrowIfNegative(expectedGeneration);
        long next = checked(expectedGeneration + 1);
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        if (ReadFence(fenceAddress, transaction) != expectedGeneration)
            throw new DBConcurrencyException("Fence generation changed. Reconcile ownership before retry.");

        using var command = Command("""
            INSERT INTO IfxRevisionFences(Address,Generation) VALUES(@address,@next)
            ON CONFLICT(Address) DO UPDATE SET Generation=excluded.Generation
            """, transaction, ("address", fenceAddress), ("next", next));
        command.ExecuteNonQuery();
        transaction.Commit();
        return next;
    }

    private long ReadFence(string fenceAddress, DbTransaction? transaction)
    {
        using var command = Command("SELECT Generation FROM IfxRevisionFences WHERE Address=@address",
            transaction, ("address", fenceAddress));
        return command.ExecuteScalar() is long generation ? generation : 0;
    }

    /// <summary>Zero expects absence. An identical retry returns its original receipt even after later commits.</summary>
    public RecordRevision Commit(string address, long expectedRevision, string requestId, string content)
        => CommitCore(address, expectedRevision, requestId, content, null, 0);

    /// <summary>
    /// Commit only while the required host-local fence generation is current in the same database.
    /// The caller owns authentication and authorization.
    /// </summary>
    public RecordRevision CommitIfCurrent(string fenceAddress, long requiredGeneration,
        string address, long expectedRevision, string requestId, string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fenceAddress);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(requiredGeneration);
        return CommitCore(address, expectedRevision, requestId, content, fenceAddress, requiredGeneration);
    }

    private RecordRevision CommitCore(string address, long expectedRevision, string requestId, string content,
        string? fenceAddress, long requiredGeneration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(address);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestId);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentOutOfRangeException.ThrowIfNegative(expectedRevision);
        long next = checked(expectedRevision + 1);
        string hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(content)));
        var receipt = new RecordRevision(address, next, requestId, content, hash);
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        if (fenceAddress is not null && ReadFence(fenceAddress, transaction) != requiredGeneration)
            throw new DBConcurrencyException("Fence generation changed. Reconcile ownership before retry.");

        using var lookup = ByRequest(requestId, transaction);
        if (ReadOne(lookup) is { } previous)
        {
            if (previous != receipt) throw new InvalidOperationException("Request ID already used for another mutation.");
            transaction.Commit();
            return previous;
        }
        using var insert = Command("""
            INSERT INTO IfxRevisions(Address,Revision,RequestId,Content,Sha256)
            SELECT @address,@next,@request,@content,@hash
            WHERE COALESCE((SELECT MAX(Revision) FROM IfxRevisions WHERE Address=@address),0)=@expected
            """, transaction, ("address", address), ("next", next), ("request", requestId),
            ("content", content), ("hash", hash), ("expected", expectedRevision));
        if (insert.ExecuteNonQuery() != 1) throw new DBConcurrencyException("Record revision changed. Reconcile before retry.");
        transaction.Commit();
        return receipt;
    }

    /// <summary>Single publisher. Retry the oldest outstanding receipt until the destination confirms it.</summary>
    public RecordRevision? NextPublication()
    {
        using var command = Command("""
            SELECT Address,Revision,RequestId,Content,Sha256 FROM IfxRevisions
            WHERE Published=0 ORDER BY Sequence LIMIT 1
            """);
        return ReadOne(command);
    }

    public void ConfirmPublication(string requestId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requestId);
        MarkPublished(requestId, null);
    }

    /// <summary>
    /// Confirm a publication with a destination revision and independently observed content digest.
    /// The caller must authenticate the destination and verify delivery before calling.
    /// </summary>
    public void ConfirmPublication(string requestId, string destinationRevision, string contentSha256)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requestId);
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationRevision);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentSha256);

        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        using var lookup = ByRequest(requestId, transaction);
        var receipt = ReadOne(lookup) ?? throw new InvalidOperationException("Unknown publication.");
        if (!string.Equals(receipt.Sha256, contentSha256, StringComparison.Ordinal))
            throw new InvalidDataException("Published content does not match the committed digest.");

        string? previous = ReadPublicationRevision(requestId, transaction);
        if (previous is not null && !string.Equals(previous, destinationRevision, StringComparison.Ordinal))
            throw new InvalidOperationException("Publication evidence conflicts with the recorded destination revision.");

        MarkPublished(requestId, transaction);
        if (previous is null)
        {
            using var evidence = Command("""
                INSERT INTO IfxPublicationEvidence(RequestId,DestinationRevision) VALUES(@request,@destination)
                """, transaction, ("request", requestId), ("destination", destinationRevision));
            evidence.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    /// <summary>Return the recorded destination revision, or null for unconfirmed or legacy publications.</summary>
    public string? ReadPublicationRevision(string requestId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requestId);
        return ReadPublicationRevision(requestId, null);
    }

    private string? ReadPublicationRevision(string requestId, DbTransaction? transaction)
    {
        using var command = Command("SELECT DestinationRevision FROM IfxPublicationEvidence WHERE RequestId=@request",
            transaction, ("request", requestId));
        return command.ExecuteScalar() as string;
    }

    private void MarkPublished(string requestId, DbTransaction? transaction)
    {
        using var command = Command("""
            UPDATE IfxRevisions SET Published=1 WHERE RequestId=@request AND
            (Published=1 OR Sequence=(SELECT MIN(Sequence) FROM IfxRevisions WHERE Published=0))
            """, transaction, ("request", requestId));
        if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("Unknown or out-of-order publication.");
    }

    private DbCommand ByRequest(string id, DbTransaction? transaction) =>
        Command("SELECT Address,Revision,RequestId,Content,Sha256 FROM IfxRevisions WHERE RequestId=@request",
            transaction, ("request", id));

    private static RecordRevision? ReadOne(DbCommand command)
    {
        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadCurrent(reader) : null;
    }

    private static RecordRevision ReadCurrent(DbDataReader reader)
    {
        var result = new RecordRevision(reader.GetString(0), reader.GetInt64(1), reader.GetString(2), reader.GetString(3), reader.GetString(4));
        if (Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(result.Content))) != result.Sha256)
            throw new InvalidDataException("Stored content does not match its digest.");
        return result;
    }

    private DbCommand Command(string sql, DbTransaction? transaction = null, params (string Name, object? Value)[] values)
    {
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        foreach (var (name, value) in values)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@" + name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }
        return command;
    }
}
