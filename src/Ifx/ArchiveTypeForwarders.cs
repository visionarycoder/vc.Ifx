using System.Runtime.CompilerServices;

// Keep calls compiled against the original Ifx archive type definitions working.
[assembly: TypeForwardedTo(typeof(vc.Ifx.Archiving.ArchiveEntry))]
[assembly: TypeForwardedTo(typeof(vc.Ifx.Archiving.ArchiveExtractionOptions))]
[assembly: TypeForwardedTo(typeof(vc.Ifx.Archiving.ArchiveExtractionResult))]
[assembly: TypeForwardedTo(typeof(vc.Ifx.Archiving.GZip.GZipArchive))]
[assembly: TypeForwardedTo(typeof(vc.Ifx.Archiving.GZip.ServiceCollectionExtensions))]
[assembly: TypeForwardedTo(typeof(vc.Ifx.Archiving.IArchiveProvider))]
[assembly: TypeForwardedTo(typeof(vc.Ifx.Archiving.SevenZip.ServiceCollectionExtensions))]
[assembly: TypeForwardedTo(typeof(vc.Ifx.Archiving.SevenZip.SevenZipArchive))]
[assembly: TypeForwardedTo(typeof(vc.Ifx.Archiving.Tar.ServiceCollectionExtensions))]
[assembly: TypeForwardedTo(typeof(vc.Ifx.Archiving.Tar.TarArchive))]
[assembly: TypeForwardedTo(typeof(vc.Ifx.Archiving.Zip.ServiceCollectionExtensions))]
[assembly: TypeForwardedTo(typeof(vc.Ifx.Archiving.Zip.ZipArchive))]
