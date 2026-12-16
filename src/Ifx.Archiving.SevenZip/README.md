---
title: "vc.Ifx.Archiving.SevenZip"
doc_type: readme
status: active
last_updated: 2026-12-16
---

# vc.Ifx.Archiving.SevenZip

[SevenZipArchive](SevenZipArchive.cs) implements `IArchiveProvider` for listing and extracting 7z files. SharpCompress and the base archive package ship as dependencies. The provider has no archive creation API.

The examples use the Microsoft.Extensions.DependencyInjection package to create a service provider.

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
