using Microsoft.Extensions.Logging.Abstractions;
using vc.Ifx.Storage;
using vc.Ifx.Storage.Local;

namespace vc.Ifx.UnitTests.Storage;

[TestClass]
public sealed class StorageAsyncContractTests
{
    [TestMethod]
    public async Task LocalProviderSupportsEveryAsynchronousLookupAndRejectsCancellation()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            IStorageProvider provider = new LocalStorageProvider(new LocalStorageOptions { RootPath = directory.FullName },
                NullLogger<LocalStorageProvider>.Instance);
            string folder = Path.Combine(directory.FullName, "folder");
            string file = Path.Combine(folder, "file.txt");
            await provider.CreateDirectoryAsync(folder);
            await provider.WriteAllTextAsync(file, "example");
            Assert.IsTrue(await provider.FileExistsAsync(file));
            Assert.IsTrue(await provider.FileExistsAsync(new FileInfo(file)));
            Assert.IsTrue(await provider.DirectoryExistsAsync(folder));
            CollectionAssert.AreEqual(new[] { file }, await provider.GetFilesAsync(folder, "*.txt"));
            CollectionAssert.AreEqual(new[] { folder }, await provider.GetDirectoriesAsync(directory.FullName));
            var token = new CancellationToken(true);
            await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => provider.FileExistsAsync(file, token));
            await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => provider.FileExistsAsync(new FileInfo(file), token));
            await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => provider.DirectoryExistsAsync(folder, token));
            await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => provider.GetFilesAsync(folder, "*", token));
            await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => provider.GetDirectoriesAsync(folder, "*", token));
        }
        finally
        {
            directory.Delete(true);
        }
    }
}
