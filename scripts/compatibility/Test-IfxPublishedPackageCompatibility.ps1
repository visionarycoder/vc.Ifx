#Requires -Version 7.0
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string] $PackageDirectory,
    [Parameter(Mandatory)][string] $ManifestSha256,
    [string] $BaselinePackageDirectory
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
# 5.0.4 was published to GitHub Packages before stable tags governed both feeds.
$publishedVersion = '5.0.4'
$publishedRevision = 'a1aeb06f5db3c30761305ade602834d89800bf5a'
$repositoryUrl = 'https://github.com/visionarycoder/vc.Ifx'
$packages = @(
    @{
        Id = 'vc.Ifx'
        Project = 'src/Ifx/Ifx.csproj'
        Assembly = 'Ifx.dll'
        Frameworks = [ordered]@{
            'net10.0' = 'net10.0'
            'net10.0-windows' = 'net10.0-windows7.0'
            'net10.0-android' = 'net10.0-android36.0'
        }
    }
    @{
        Id = 'vc.Ifx.Roslyn.Core'
        Project = 'src/Ifx.Roslyn.Core/Ifx.Roslyn.Core.csproj'
        Assembly = 'Ifx.Roslyn.Core.dll'
        Frameworks = [ordered]@{ 'netstandard2.0' = 'netstandard2.0' }
    }
)
foreach ($extension in @('Analyzers', 'Generators', 'CodeFixes')) {
    $name = "Ifx.Roslyn.$extension"
    $packages += @{
        Id = "vc.$name"
        Project = "src/$name/$name.csproj"
        Assembly = "$name.dll"
        Frameworks = [ordered]@{ 'netstandard2.0' = 'netstandard2.0' }
        AssetDirectory = 'analyzers/dotnet/cs'
    }
}

function Restore-PublishedPackages([string] $Directory) {
    if ([string]::IsNullOrWhiteSpace($env:IFX_PACKAGE_BASELINE_TOKEN) -or
        [string]::IsNullOrWhiteSpace($env:GITHUB_ACTOR)) {
        throw 'Provide a package read token and GitHub actor, or specify the released archives with -BaselinePackageDirectory.'
    }

    # PackageDownload restores the exact archives without resolving a consumer dependency graph.
    $project = Join-Path $Directory 'Baseline.proj'
    $items = foreach ($package in $packages) { "    <PackageDownload Include=`"$($package.Id)`" Version=`"[$publishedVersion]`" />" }
    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup>
  <ItemGroup>
$($items -join "`n")
  </ItemGroup>
</Project>
"@ | Set-Content -LiteralPath $project -Encoding utf8
    $config = Join-Path $Directory 'NuGet.Config'
    @'
<configuration>
  <packageSources>
    <clear />
    <add key="IfxReleaseBaseline" value="https://nuget.pkg.github.com/visionarycoder/index.json" />
  </packageSources>
</configuration>
'@ | Set-Content -LiteralPath $config -Encoding utf8

    $priorCredentials = $env:NuGetPackageSourceCredentials_IfxReleaseBaseline
    try {
        $env:NuGetPackageSourceCredentials_IfxReleaseBaseline =
            "Username=$env:GITHUB_ACTOR;Password=$env:IFX_PACKAGE_BASELINE_TOKEN;ValidAuthenticationTypes=Basic"
        dotnet restore $project --configfile $config --packages (Join-Path $Directory 'packages') --no-http-cache `
            -m:1 -p:BuildInParallel=false -p:NuGetAudit=false --verbosity minimal
        if ($LASTEXITCODE -ne 0) { throw 'Could not restore the released Ifx baseline archives from GitHub Packages.' }
    }
    finally { $env:NuGetPackageSourceCredentials_IfxReleaseBaseline = $priorCredentials }
}

function Export-PackageAssemblies(
    [string] $ArchivePath, [hashtable] $Package, [string] $Version, [string] $Revision, [string] $Destination
) {
    $archive = [IO.Compression.ZipFile]::OpenRead($ArchivePath)
    try {
        $specification = $archive.GetEntry("$($Package.Id).nuspec")
        if ($null -eq $specification) { throw "Missing package metadata in $ArchivePath." }
        $reader = [IO.StreamReader]::new($specification.Open())
        try { [xml] $spec = $reader.ReadToEnd() } finally { $reader.Dispose() }
        $metadata = $spec.SelectSingleNode('/*[local-name()="package"]/*[local-name()="metadata"]')
        $repository = $metadata.SelectSingleNode('*[local-name()="repository"]')
        if ($metadata.id -cne $Package.Id -or $metadata.version -cne $Version -or $null -eq $repository -or
            $repository.GetAttribute('url') -cne $repositoryUrl -or $repository.GetAttribute('commit') -cne $Revision) {
            throw "Package identity or source revision mismatch in $ArchivePath."
        }
        foreach ($framework in $Package.Frameworks.Keys) {
            $directoryInArchive = $Package['AssetDirectory'] ?? "lib/$($Package.Frameworks[$framework])"
            $asset = "$directoryInArchive/$($Package.Assembly)"
            $entries = @($archive.Entries | Where-Object FullName -CEQ $asset)
            if ($entries.Count -ne 1) { throw "Expected one $asset entry in $ArchivePath." }
            $directory = Join-Path $Destination $framework
            $null = New-Item -ItemType Directory -Path $directory
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entries[0], (Join-Path $directory $Package.Assembly))
        }
    }
    finally { $archive.Dispose() }
}

$revision = (& git -C $root rev-parse HEAD).Trim()
if ($LASTEXITCODE -ne 0 -or $revision -cnotmatch '\A[0-9a-f]{40}\z') { throw 'Cannot determine candidate revision.' }
$packageRoot = (Resolve-Path -LiteralPath $PackageDirectory).Path
Import-Module (Join-Path $root 'scripts/packaging/PackageArtifactManifest.psm1') -Force
$manifest = Test-PackageArtifactManifest -Directory $packageRoot -Revision $revision -ManifestSha256 $ManifestSha256
$candidateVersions = @($manifest.packages | ForEach-Object { $_.version } | Select-Object -Unique)
if ($candidateVersions.Count -ne 1) { throw 'Expected a shared candidate package version.' }
$candidateVersion = [version]($candidateVersions[0] -split '-', 2)[0]

# A release tag on this candidate has not been published yet. Use its predecessor.
$tags = @(git -C $root tag --merged HEAD --list 'v[0-9]*' --sort=-version:refname)
if ($LASTEXITCODE -ne 0) { throw 'Could not list stable releases reachable from the candidate.' }
foreach ($tag in $tags) {
    if ($tag -cnotmatch '^v(\d+\.\d+\.\d+)$') { continue }
    $tagVersion = [version]$Matches[1]
    if ($tagVersion -lt [version]$publishedVersion -or $tagVersion -gt $candidateVersion) { continue }
    $tagRevision = (git -C $root rev-parse "refs/tags/$tag^{commit}").Trim()
    if ($LASTEXITCODE -ne 0) { throw "Could not resolve release tag $tag." }
    if ($tagRevision -ceq $revision) { continue }
    $publishedVersion = $tagVersion.ToString()
    $publishedRevision = $tagRevision
    break
}
$publishedMajor = ([version]$publishedVersion).Major
Write-Host "Published package baseline: $publishedVersion ($publishedRevision)."

$tempRoot = (Resolve-Path -LiteralPath ([IO.Path]::GetTempPath())).Path
$scratch = Join-Path $tempRoot "ifx-package-api-$([guid]::NewGuid().ToString('N'))"
$null = New-Item -ItemType Directory -Path $scratch
Push-Location -LiteralPath $root
try {
    if ($BaselinePackageDirectory) {
        $baselineRoot = (Resolve-Path -LiteralPath $BaselinePackageDirectory).Path
    } else {
        Restore-PublishedPackages $scratch
    }

    $targets = Join-Path $PSScriptRoot 'IfxApiCompatibility.targets'
    foreach ($package in $packages) {
        $candidates = @($manifest.packages | Where-Object id -CEQ $package.Id)
        if ($candidates.Count -ne 1) { throw "Expected one staged $($package.Id) package." }
        $candidate = $candidates[0]
        $candidateMajor = ([version]($candidate.version -split '-', 2)[0]).Major
        if ($candidateMajor -gt $publishedMajor) {
            Write-Host "$($package.Id) $($candidate.version) starts a new major version after $publishedVersion."
            continue
        }

        $baselineName = "$($package.Id).$publishedVersion.nupkg"
        $baselinePath = if ($BaselinePackageDirectory) {
            Join-Path $baselineRoot $baselineName
        } else {
            Join-Path $scratch "packages/$($package.Id.ToLowerInvariant())/$publishedVersion/$($baselineName.ToLowerInvariant())"
        }
        $left = Join-Path $scratch "$($package.Id)/baseline"
        $right = Join-Path $scratch "$($package.Id)/candidate"
        Export-PackageAssemblies $baselinePath $package $publishedVersion $publishedRevision $left
        Export-PackageAssemblies (Join-Path $packageRoot $candidate.package.file) $package $candidate.version $revision $right
        foreach ($framework in $package.Frameworks.Keys) {
            Write-Host "Checking packed $($package.Id) $($candidate.version) ($framework) against $publishedVersion."
            dotnet msbuild $package.Project -nologo -t:ValidateIfxPackageApiCompatibility -m:1 -p:BuildInParallel=false `
                -p:Configuration=Release -p:BuildProjectReferences=false -warnaserror `
                "-p:TargetFramework=$framework" "-p:CustomAfterMicrosoftCommonTargets=$targets" `
                "-p:IfxApiBaselineVersion=$publishedVersion" `
                "-p:IfxPublishedBaselineAssembly=$(Join-Path $left "$framework/$($package.Assembly)")" `
                "-p:IfxCandidatePackageAssembly=$(Join-Path $right "$framework/$($package.Assembly)")"
            if ($LASTEXITCODE -ne 0) { throw "Packed API compatibility failed for $($package.Id) ($framework)." }
        }
    }
}
finally {
    Pop-Location
    $resolvedScratch = (Resolve-Path -LiteralPath $scratch).Path
    if ((Split-Path -Parent $resolvedScratch) -cne [IO.Path]::TrimEndingDirectorySeparator($tempRoot)) {
        throw 'Unexpected compatibility scratch path.'
    }
    Remove-Item -LiteralPath $resolvedScratch -Recurse -Force
}
