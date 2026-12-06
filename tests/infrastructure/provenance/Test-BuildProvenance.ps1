#Requires -Version 7.0
[CmdletBinding()]
param()
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../..'))
Import-Module (Join-Path $root 'scripts/testing/BuildProvenance.psm1') -Force
$identity = if ($IsWindows) { $root.ToUpperInvariant() } else { $root }
$digest = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($identity)))
$mutex = [Threading.Mutex]::new($false, "vc.Ifx.FrameworkTests.$digest")
$acquired = $false
$checks = [Collections.Generic.List[string]]::new()
$run = Join-Path $root "test-results/provenance-regressions/$([Guid]::NewGuid().ToString('N'))"
$fixture = Join-Path $run 'fixture'
$build = Join-Path $run 'build'
function Assert-Rejected([string] $Name, [scriptblock] $Action, [string] $Pattern) {
    $message = $null
    try { & $Action | Out-Null } catch { $message = $_.Exception.Message }
    if (-not $message -or $message -notmatch $Pattern) { throw "$Name did not fail as expected: $message" }
    $checks.Add($Name)
}
function Test-Mutation([string] $Name, [string] $Path, [switch] $Missing) {
    $bytes = [IO.File]::ReadAllBytes($Path)
    $attributes = [IO.File]::GetAttributes($Path)
    try {
        if ($IsWindows) { [IO.File]::SetAttributes($Path, [IO.FileAttributes]::Normal) }
        if ($Missing) { Remove-Item -LiteralPath $Path -Force } else { [IO.File]::AppendAllText($Path, 'changed') }
        if (-not $Missing) { [IO.File]::SetAttributes($Path, $attributes) }
        Assert-Rejected $Name { Assert-IfxBuildProvenance -BuildDirectory $build } 'Changed build input/output|Missing build input/output'
    } finally {
        if ($IsWindows -and (Test-Path -LiteralPath $Path)) { [IO.File]::SetAttributes($Path, [IO.FileAttributes]::Normal) }
        [IO.File]::WriteAllBytes($Path, $bytes)
        [IO.File]::SetAttributes($Path, $attributes)
    }
}
$originalDefines = $env:DefineConstants
try {
    $acquired = $mutex.WaitOne([TimeSpan]::FromMinutes(20))
    if (-not $acquired) { throw 'Timed out waiting for framework mutex.' }
    New-Item -ItemType Directory -Path $fixture | Out-Null
    '<Project><PropertyGroup><ImportDirectoryPackagesProps>false</ImportDirectoryPackagesProps><ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally><EnableWindowsTargeting>true</EnableWindowsTargeting></PropertyGroup></Project>' | Set-Content (Join-Path $fixture 'Directory.Build.props')
    "<Project><Import Project=`"$root/Directory.Build.targets`" /></Project>" | Set-Content (Join-Path $fixture 'Directory.Build.targets')
    '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFrameworks>net10.0;net10.0-windows</TargetFrameworks><IsPackable>false</IsPackable><DebugType>portable</DebugType></PropertyGroup><ItemGroup><Compile Remove="consumer-net/**/*.cs;consumer-windows/**/*.cs" /><EmbeddedResource Include="*.json" /><Protobuf Include="*.proto" /><Content Include=".provenance-mapping" CopyToOutputDirectory="Always" /></ItemGroup></Project>' | Set-Content (Join-Path $fixture 'Fixture.csproj')
    'public record Value(int Number);' | Set-Content (Join-Path $fixture 'Value.cs')
    $consumer = Join-Path $fixture 'consumer-net'
    $consumerWindows = Join-Path $fixture 'consumer-windows'
    New-Item -ItemType Directory -Path $consumer, $consumerWindows | Out-Null
    '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net10.0</TargetFramework><OutputType>Exe</OutputType><IsPackable>false</IsPackable><DebugType>portable</DebugType></PropertyGroup><ItemGroup><ProjectReference Include="../Fixture.csproj" SetConfiguration="Configuration=$(Configuration)" /></ItemGroup></Project>' | Set-Content (Join-Path $consumer 'Consumer.csproj')
    '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net10.0-windows</TargetFramework><OutputType>Exe</OutputType><IsPackable>false</IsPackable><DebugType>portable</DebugType></PropertyGroup><ItemGroup><ProjectReference Include="../Fixture.csproj" SetConfiguration="Configuration=$(Configuration)" /></ItemGroup></Project>' | Set-Content (Join-Path $consumerWindows 'Consumer.Windows.csproj')
    '<Solution><Project Path="consumer-net/Consumer.csproj" /><Project Path="consumer-windows/Consumer.Windows.csproj" /></Solution>' | Set-Content (Join-Path $fixture 'Fixture.slnx')
    'using System; Console.WriteLine(new Value(42).Number);' | Set-Content (Join-Path $consumer 'Consumer.cs')
    'using System; Console.WriteLine(new Value(42).Number);' | Set-Content (Join-Path $consumerWindows 'Consumer.Windows.cs')
    '{"type":"object"}' | Set-Content (Join-Path $fixture 'schema.json')
    'syntax = "proto3";' | Set-Content (Join-Path $fixture 'dispatch.proto')
    'source-root-mapping' | Set-Content (Join-Path $fixture '.provenance-mapping')
    $env:DefineConstants = 'PROVENANCE_FIRST;PROVENANCE_SECOND'
    & (Join-Path $root 'scripts/Invoke-FrameworkTests.ps1') -BuildOnly -Project ([IO.Path]::GetRelativePath($root, (Join-Path $fixture 'Fixture.slnx'))) -Configuration Debug -ReportBuildDirectory $build -WarningsAsErrors
    $env:DefineConstants = 'PROVENANCE_SECOND;PROVENANCE_FIRST'
    $result = Assert-IfxBuildProvenance -BuildDirectory $build -Configuration Debug
    $checks.Add('equivalent compiler symbol order accepted')
    $projects = @($result.manifest.projects)
    $fixtureProjects = @($projects | Where-Object projectPath -CEQ (Join-Path $fixture 'Fixture.csproj'))
    $frameworks = @($fixtureProjects | ForEach-Object { $_.settings.TargetFramework } | Sort-Object -Unique)
    if ($projects.Count -ne 4 -or $fixtureProjects.Count -ne 2 -or $frameworks -cnotcontains 'net10.0' -or $frameworks -cnotcontains 'net10.0-windows') { throw 'Multi-target producer and consumer identities were not captured separately.' }
    $checks.Add('multi-target producer and consumer builds captured per-framework')
    $project = $fixtureProjects | Where-Object { $_.settings.TargetFramework -ceq 'net10.0' } | Select-Object -First 1
    $hiddenOutput = Join-Path $project.settings.TargetDir '.provenance-mapping'
    if ($hiddenOutput -cnotin @($project.outputs.path)) { throw 'Hidden output was not captured.' }
    if ($IsWindows) { [IO.File]::SetAttributes($hiddenOutput, [IO.FileAttributes]::Hidden) }
    $null = Assert-IfxBuildProvenance -BuildDirectory $build
    $checks.Add('hidden output included in unchanged inventory')
    $runtimeOutput = Join-Path $project.settings.TargetDir 'test-runtime-output.json'
    try {
        '{"result":"written by test"}' | Set-Content -LiteralPath $runtimeOutput
        Assert-Rejected 'additional output before test verification' { Assert-IfxBuildProvenance -BuildDirectory $build } 'Changed build output inventory'
        $null = Assert-IfxBuildProvenance -BuildDirectory $build -AllowAdditionalOutputs
        $checks.Add('test runtime output allowed after strict pre-test validation')
    } finally { Remove-Item -LiteralPath $runtimeOutput -Force -ErrorAction SilentlyContinue }
    Test-Mutation 'changed hidden output' $hiddenOutput
    Test-Mutation 'missing hidden output' $hiddenOutput -Missing
    $extraHidden = Join-Path $project.settings.TargetDir '.extra-mapping'
    try {
        'extra' | Set-Content -LiteralPath $extraHidden
        if ($IsWindows) { [IO.File]::SetAttributes($extraHidden, [IO.FileAttributes]::Hidden) }
        Assert-Rejected 'added hidden output' { Assert-IfxBuildProvenance -BuildDirectory $build } 'Changed build output inventory'
    } finally { Remove-Item -LiteralPath $extraHidden -Force }
    Test-Mutation 'changed DLL at same HEAD' $project.targetPath
    Test-Mutation 'missing DLL' $project.targetPath -Missing
    Test-Mutation 'changed PDB' ([IO.Path]::ChangeExtension($project.targetPath, '.pdb'))
    Test-Mutation 'missing PDB' ([IO.Path]::ChangeExtension($project.targetPath, '.pdb')) -Missing
    Test-Mutation 'changed handwritten record' (Join-Path $fixture 'Value.cs')
    Test-Mutation 'changed imported props' (Join-Path $fixture 'Directory.Build.props')
    Test-Mutation 'changed project' $project.projectPath
    Test-Mutation 'changed restore assets' (Join-Path $fixture 'obj/project.assets.json')
    foreach ($name in @('schema.json', 'dispatch.proto')) {
        Test-Mutation "changed non-code input $name" (Join-Path $fixture $name)
        Test-Mutation "missing non-code input $name" (Join-Path $fixture $name) -Missing
        $extra = Join-Path $fixture "extra$([IO.Path]::GetExtension($name))"
        try {
            'extra' | Set-Content -LiteralPath $extra
            Assert-Rejected "added non-code input $name" { Assert-IfxBuildProvenance -BuildDirectory $build } 'Changed non-code input inventory'
        } finally { Remove-Item -LiteralPath $extra }
    }
    $added = Join-Path $fixture 'Added.cs'
    try {
        'public class Added {}' | Set-Content $added
        Assert-Rejected 'added source' { Assert-IfxBuildProvenance -BuildDirectory $build } 'Changed compile source inventory'
    } finally { Remove-Item -LiteralPath $added }
    $addedOutput = Join-Path $project.settings.TargetDir 'extra.dll'
    try {
        'extra' | Set-Content $addedOutput
        Assert-Rejected 'added output' { Assert-IfxBuildProvenance -BuildDirectory $build } 'Changed build output inventory'
    } finally { Remove-Item -LiteralPath $addedOutput }
    $oldDefines = $env:DefineConstants
    try {
        $env:DefineConstants = 'PROVENANCE_CHANGED'
        Assert-Rejected 'changed evaluated constants' { Assert-IfxBuildProvenance -BuildDirectory $build } 'Changed build setting DefineConstants'
    } finally { $env:DefineConstants = $oldDefines }
    Assert-Rejected 'wrong configuration' { Assert-IfxBuildProvenance -BuildDirectory $build -Configuration Release } 'configuration mismatch'
    Assert-Rejected 'wrong selection' { Assert-IfxBuildProvenance -BuildDirectory $build -Selection @{ Fingerprint = 'wrong' } } 'selection mismatch'
    Assert-Rejected 'uncaptured test project' { Assert-IfxBuildProvenance -BuildDirectory $build -RequiredProject (Join-Path $fixture 'Missing.csproj') } 'not compiled'
    Assert-Rejected 'missing build identity' { Assert-IfxBuildProvenance -BuildDirectory $fixture } 'Missing build identity'
    $manifestBytes = [IO.File]::ReadAllBytes($result.path)
    try {
        [IO.File]::AppendAllText($result.path, ' ')
        Assert-Rejected 'changed completed identity' { Assert-IfxBuildProvenance -BuildDirectory $build } 'does not match completed build'
    } finally { [IO.File]::WriteAllBytes($result.path, $manifestBytes) }
    $absent = @($project.absentInputs | Where-Object { $_.StartsWith($fixture + [IO.Path]::DirectorySeparatorChar, [StringComparison]::Ordinal) })
    if ($absent.Count -eq 0) { throw 'Fixture must record an absent local analyzer configuration.' }
    try {
        '' | Set-Content -LiteralPath $absent[0]
        # Unix dotfiles are hidden; model that attribute on Windows as well.
        if ($IsWindows) { [IO.File]::SetAttributes($absent[0], [IO.FileAttributes]::Hidden) }
        Assert-Rejected 'added previously absent config' { Assert-IfxBuildProvenance -BuildDirectory $build } 'Added build input'
    } finally { Remove-Item -LiteralPath $absent[0] -Force }
    if (Test-Path -LiteralPath $absent[0]) { throw 'Temporary hidden analyzer configuration was not removed.' }
    $checks.Add('hidden analyzer configuration cleanup')
    $coverage = Join-Path $run 'coverage'
    New-Item -ItemType Directory -Path $coverage | Out-Null
    @{ noBuild = $true; buildIdentity = @{ sha256 = $result.sha256 } } | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $coverage 'run-context.json')
    Copy-Item -LiteralPath $result.path -Destination (Join-Path $coverage 'consumed-build-identity.json')
    @{ sha256 = $result.sha256; restoredOutputsVerified = $true } | ConvertTo-Json | Set-Content (Join-Path $coverage 'build-identity-verified.json')
    $null = Assert-IfxBuildProvenance -BuildDirectory $build -CoverageRunDirectory $coverage
    $checks.Add('matching consumed coverage identity')
    [IO.File]::AppendAllText((Join-Path $coverage 'consumed-build-identity.json'), ' ')
    Assert-Rejected 'changed consumed identity' { Assert-IfxBuildProvenance -BuildDirectory $build -CoverageRunDirectory $coverage } 'not bound'
    Remove-Item -LiteralPath (Join-Path $coverage 'consumed-build-identity.json')
    Assert-Rejected 'missing consumed identity' { Assert-IfxBuildProvenance -BuildDirectory $build -CoverageRunDirectory $coverage } 'not bound'
    Copy-Item -LiteralPath $result.path -Destination (Join-Path $coverage 'consumed-build-identity.json') -Force
    @{ sha256 = $result.sha256; restoredOutputsVerified = $false } | ConvertTo-Json | Set-Content (Join-Path $coverage 'build-identity-verified.json')
    Assert-Rejected 'unverified restored outputs' { Assert-IfxBuildProvenance -BuildDirectory $build -CoverageRunDirectory $coverage } 'did not verify'
    $null = Assert-IfxBuildProvenance -BuildDirectory $build
    $checks.Add('all fixture mutations restored')
    @{ passed = $checks.Count; checks = @($checks); buildIdentity = $result.path } | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $run 'results.json')
    Write-Host "PASS: $($checks.Count) provenance checks. Artifacts: $run"
    $global:LASTEXITCODE = 0
} finally {
    $env:DefineConstants = $originalDefines
    if ($acquired) { $mutex.ReleaseMutex() }
    $mutex.Dispose()
}
