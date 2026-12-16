---
title: "vc.Ifx.Archiving"
doc_type: readme
status: active
last_updated: 2026-12-16
---

# vc.Ifx.Archiving

This package includes BCL-backed GZip, TAR, and ZIP providers. Use the separate [vc.Ifx.Archiving.SevenZip package](../Ifx.Archiving.SevenZip/README.md) for 7z listing and extraction.

The examples use the Microsoft.Extensions.DependencyInjection package to create a service provider.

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
