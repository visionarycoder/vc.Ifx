---
title: "vc.Ifx.Archiving"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# vc.Ifx.Archiving

The `Ifx` runtime includes BCL-backed GZip, TAR and ZIP providers. The [SevenZip provider](SevenZip/README.md) uses SharpCompress for 7z listing and extraction.

## Providers

| Format | Provider | Registration |
| --- | --- | --- |
| GZip | `GZipArchive` | `AddGZipArchiveProvider()` |
| TAR | `TarArchive` | `AddTarArchiveProvider()` |
| ZIP | `ZipArchive` | `AddZipArchiveProvider()` |
| 7z | `SevenZipArchive` | `AddSevenZipArchiving()` |

Each provider implements `IArchiveProvider` and supports listing and extraction.
GZip represents one compressed stream as one logical entry; `.tgz` output is
named as a `.tar` payload. TAR and ZIP preserve their archive entry paths and
reject extraction paths that resolve outside the destination directory.

```csharp
using Microsoft.Extensions.DependencyInjection;
using vc.Ifx.Archiving;
using vc.Ifx.Archiving.Zip;

ServiceCollection services = new();
services.AddZipArchiveProvider();

using ServiceProvider provider = services.BuildServiceProvider();
IArchiveProvider archiveProvider = provider.GetRequiredService<IArchiveProvider>();
ArchiveExtractionResult result = await archiveProvider.ExtractAsync(
    archivePath: @"C:\archives\sample.zip",
    destinationDirectory: @"C:\output");
```
