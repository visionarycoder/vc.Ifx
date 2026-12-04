namespace vc.Ifx.Storage.Sqlite;

/// <summary>An immutable write receipt and the content committed at that revision.</summary>
public sealed record RecordRevision(string Address, long Revision, string RequestId, string Content, string Sha256);
