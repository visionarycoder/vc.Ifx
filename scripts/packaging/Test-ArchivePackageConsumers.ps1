#Requires -Version 7.0
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string] $PackageDirectory,
    [Parameter(Mandatory)][string] $Version,
    [Parameter(Mandatory)][string] $PreviousIfxAssembly,
    [string] $DependencySource = 'https://api.nuget.org/v3/index.json'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Invoke-DotNet([string[]] $Arguments) {
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) { throw "dotnet failed: $($Arguments -join ' ')" }
}

$feed = [Security.SecurityElement]::Escape((Resolve-Path -LiteralPath $PackageDirectory).Path)
$previous = [Security.SecurityElement]::Escape((Resolve-Path -LiteralPath $PreviousIfxAssembly).Path)
$source = [Security.SecurityElement]::Escape($DependencySource)
$root = Join-Path ([IO.Path]::GetTempPath()) ('ifx-archive-consumers-' + [Guid]::NewGuid().ToString('N'))
$null = New-Item -Path $root -ItemType Directory
$config = Join-Path $root 'NuGet.config'
@"
<configuration>
  <packageSources><clear /><add key="candidate" value="$feed" /><add key="dependencies" value="$source" /></packageSources>
  <packageSourceMapping>
    <clear />
    <packageSource key="candidate"><package pattern="vc.Ifx" /><package pattern="vc.Ifx.Archiving*" /></packageSource>
    <packageSource key="dependencies"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
"@ | Set-Content -LiteralPath $config
$packages = Join-Path $root 'packages'
$restore = @('--configfile', $config, '--packages', $packages, '--disable-parallel', '-m:1', '-p:BuildInParallel=false')
if (Test-Path -LiteralPath $DependencySource -PathType Container) { $restore += '-p:NuGetAudit=false' }

$archive = 'vc.Ifx.Archiving'
$sevenZip = 'vc.Ifx.Archiving.SevenZip'
$di = 'Microsoft.Extensions.DependencyInjection.Abstractions'
$expected = @{
    $archive = @($archive, $di); $sevenZip = @($archive, $sevenZip, $di, 'SharpCompress')
}
foreach ($id in @($archive, $sevenZip, 'vc.Ifx', 'LegacyCaller')) {
    $directory = Join-Path $root $id
    $null = New-Item -Path $directory -ItemType Directory
    $project = Join-Path $directory 'Probe.csproj'
    $reference = if ($id -ceq 'LegacyCaller') {
        # Runtime dependencies come from the validated candidate packages.
        '<Reference Include="Ifx" HintPath="{0}" Private="false" ExternallyResolved="true" />' -f $previous
    } else {
        '<PackageReference Include="{0}" Version="[{1}]" />' -f $id, $Version
    }
    $symbols = switch ($id) {
        $sevenZip { 'SEVENZIP' }
        'vc.Ifx' { 'SEVENZIP;FULL' }
    }
    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
    <DefineConstants>$symbols</DefineConstants>
    <AssemblyName>$id.Probe</AssemblyName>
  </PropertyGroup>
  <ItemGroup>$reference</ItemGroup>
</Project>
"@ | Set-Content -LiteralPath $project
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'ArchiveConsumer.cs.txt') -Destination (Join-Path $directory 'Program.cs')
    Invoke-DotNet (@('restore', $project) + $restore)
    Invoke-DotNet @('build', $project, '-c', 'Release', '--no-restore', '-m:1', '-p:BuildInParallel=false', '-warnaserror')
    $assets = Get-Content -LiteralPath (Join-Path $directory 'obj/project.assets.json') -Raw | ConvertFrom-Json -AsHashtable
    if (@($assets.libraries.Values | Where-Object type -EQ 'project').Count) { throw "$id restored a project reference." }
    if ($expected.ContainsKey($id)) {
        $actual = @($assets.libraries.Keys | ForEach-Object { $_.Split('/')[0] } | Sort-Object)
        if (($actual -join ',') -cne (($expected[$id] | Sort-Object) -join ',')) {
            throw "$id restored an unexpected package set: $($actual -join ', ')."
        }
    }
    $output = Join-Path $directory 'bin/Release/net10.0'
    $assembly = Join-Path $output "$id.Probe.dll"
    if ($id -ceq 'vc.Ifx') { $fullOutput = $output }
    if ($id -ceq 'LegacyCaller') {
        $hash = (Get-FileHash -LiteralPath $assembly).Hash
        $deployed = Join-Path $fullOutput 'LegacyCaller.Probe.dll'
        Copy-Item -LiteralPath $assembly -Destination $deployed
        if ((Get-FileHash -LiteralPath $deployed).Hash -cne $hash) { throw 'The legacy caller was modified.' }
        Invoke-DotNet @('exec', '--depsfile', (Join-Path $fullOutput 'vc.Ifx.Probe.deps.json'),
            '--runtimeconfig', (Join-Path $fullOutput 'vc.Ifx.Probe.runtimeconfig.json'), $deployed)
    } else {
        Invoke-DotNet @('exec', $assembly)
    }
}
Write-Host 'Archive-only, SevenZip, full package, and pre-split binary consumers passed.'
