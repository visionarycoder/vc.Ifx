---
title: "vc.Ifx.Archiving.SevenZip"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# vc.Ifx.Archiving.SevenZip

[SevenZipArchive](SevenZipArchive.cs) implements `IArchiveProvider` for listing and extracting 7z files. SharpCompress ships as a dependency of `Ifx`. The provider has no archive creation API.

## Usage

```csharp
using Microsoft.Extensions.DependencyInjection;
using vc.Ifx.Archiving;
using vc.Ifx.Archiving.SevenZip;

ServiceCollection services = new();
services.AddSevenZipArchiving();

using ServiceProvider provider = services.BuildServiceProvider();
IArchiveProvider archiveProvider = provider.GetRequiredService<IArchiveProvider>();

ArchiveExtractionResult result = await archiveProvider.ExtractAsync(
    archivePath: @"C:\archives\sample.7z",
    destinationDirectory: @"C:\output");
```
