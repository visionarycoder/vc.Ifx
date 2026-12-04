namespace vc.Ifx.Storage;

/// <summary>Asynchronous file and directory operations for local and remote providers.</summary>
/// <remarks>Use IObjectStorageProvider for provider-neutral object operations.</remarks>
public interface IStorageProvider
{
    Task<bool> FileExistsAsync(string path, CancellationToken cancellationToken = default);

    Task<bool> FileExistsAsync(FileInfo fileInfo, CancellationToken cancellationToken = default);

    Task<bool> DirectoryExistsAsync(string path, CancellationToken cancellationToken = default);

    Task<string[]> GetFilesAsync(string path, string searchPattern = "*", CancellationToken cancellationToken = default);

    Task<string[]> GetDirectoriesAsync(string path, string searchPattern = "*", CancellationToken cancellationToken = default);

    Task<string> ReadAllTextAsync(string path, CancellationToken cancellationToken = default);

    Task<byte[]> ReadAllBytesAsync(string path, CancellationToken cancellationToken = default);

    Task WriteAllTextAsync(string path, string content, CancellationToken cancellationToken = default);

    Task WriteAllBytesAsync(string path, byte[] bytes, CancellationToken cancellationToken = default);

    Task DeleteFileAsync(string path, CancellationToken cancellationToken = default);

    Task<DirectoryInfo> CreateDirectoryAsync(string path, CancellationToken cancellationToken = default);

    Task DeleteDirectoryAsync(string path, bool recursive = true, CancellationToken cancellationToken = default);

    IAsyncEnumerable<string> EnumerateFilesAsync(string path, string searchPattern = "*", CancellationToken cancellationToken = default);

    string GetFullPath(string path);

    string? GetDirectoryName(string path);

    string GetFileName(string path);
}
