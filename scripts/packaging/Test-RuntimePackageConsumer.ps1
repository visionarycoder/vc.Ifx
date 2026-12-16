#Requires -Version 7.0
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string] $Directory,
    [Parameter(Mandatory)][string] $Revision,
    [Parameter(Mandatory)][string] $ManifestSha256,
    [Parameter(Mandatory)][ValidateSet('AspNetCore', 'WindowsMaui', 'AndroidMaui')][string] $Consumer,
    [string] $DependencySource = 'https://api.nuget.org/v3/index.json'
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_CLI_USE_MSBUILD_SERVER = '0'
$env:MSBUILDDISABLENODEREUSE = '1'

function Invoke-DotNet([string[]] $Arguments) {
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) { throw "dotnet failed ($LASTEXITCODE): $($Arguments -join ' ')" }
}

function Get-Hash([string] $Path) {
    (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant()
}

function Copy-ProbeFiles([string] $Name, [string] $ProjectDirectory) {
    $source = Join-Path $PSScriptRoot "runtime-host/$Name"
    foreach ($file in (Get-ChildItem -LiteralPath $source -File -Recurse)) {
        $relative = [IO.Path]::GetRelativePath($source, $file.FullName) -replace '\.(template|txt)$'
        $destination = Join-Path $ProjectDirectory $relative
        $null = New-Item -ItemType Directory -Path (Split-Path $destination -Parent) -Force
        Copy-Item -LiteralPath $file.FullName -Destination $destination
    }
}

function Test-MauiCallback([string] $Assembly, [string] $ReportPath, [switch] $NativeWindows) {
    $callback = 'Critical AppDomain ProbeManagedException terminating=True redacted=True'
    if ($NativeWindows) {
        $start = [Diagnostics.ProcessStartInfo]::new([IO.Path]::ChangeExtension($Assembly, 'exe'))
        $arguments = @('--window', $ReportPath)
        $expected = @('MAUI native window created.', $callback)
    } else {
        $dotnet = Get-Command dotnet -CommandType Application -TotalCount 1 -ErrorAction Stop
        $start = [Diagnostics.ProcessStartInfo]::new($dotnet.Source)
        $arguments = @('exec', $Assembly, $ReportPath)
        $expected = @($callback)
    }
    $start.WorkingDirectory = Split-Path -Parent $Assembly
    $start.UseShellExecute = $false
    $start.CreateNoWindow = $true
    $start.RedirectStandardError = $true
    foreach ($argument in $arguments) { $start.ArgumentList.Add($argument) }
    $process = [Diagnostics.Process]::Start($start)
    try {
        $stderr = $process.StandardError.ReadToEndAsync()
        if (-not $process.WaitForExit(30000)) {
            $process.Kill()
            throw 'MAUI managed callback probe timed out.'
        }
        $reports = @(if (Test-Path -LiteralPath $ReportPath) { Get-Content -LiteralPath $ReportPath })
        if ($process.ExitCode -eq 0 -or ($reports -join "`n") -cne ($expected -join "`n")) {
            throw "Expected one redacted terminal MAUI report. Exit $($process.ExitCode). Reports: $($reports -join ', '). $($stderr.GetAwaiter().GetResult())"
        }
        Write-Host "MAUI startup delivered one redacted terminal AppDomain callback (child exit $($process.ExitCode))."
    } finally {
        $process.Dispose()
    }
}

$validated = (Resolve-Path -LiteralPath $Directory).Path
Import-Module (Join-Path $PSScriptRoot 'PackageArtifactManifest.psm1')
$manifest = Test-PackageArtifactManifest -Directory $validated -Revision $Revision -ManifestSha256 $ManifestSha256
$runtime = @($manifest.packages | Where-Object id -CEQ 'vc.Ifx')
if ($runtime.Count -ne 1) { throw 'Expected exactly one vc.Ifx runtime archive.' }
$runtime = $runtime[0]
$runtimePackages = @($manifest.packages | Where-Object id -CIn @('vc.Ifx', 'vc.Ifx.Archiving', 'vc.Ifx.Archiving.SevenZip'))
if ($runtimePackages.Count -ne 3) { throw 'Expected the full and both optional archive packages.' }
$temp = if ($env:RUNNER_TEMP) { $env:RUNNER_TEMP } else { [IO.Path]::GetTempPath() }
$root = Join-Path $temp "ifx-runtime-$([Guid]::NewGuid().ToString('N'))"
$feed = Join-Path $root 'feed'
$packages = Join-Path $root 'packages'
$projectDirectory = Join-Path $root 'app'
$output = Join-Path $root 'publish'
$null = New-Item -ItemType Directory -Path $feed
$archivePath = Join-Path $feed $runtime.package.file
foreach ($entry in $runtimePackages) {
    Copy-Item -LiteralPath (Join-Path $validated $entry.package.file) -Destination $feed
}
Copy-Item -LiteralPath (Join-Path $validated $manifest.sdk.file) -Destination $root

Write-Host "Testing $Consumer with vc.Ifx $($runtime.version), candidate $Revision."
Write-Host "Manifest SHA256 $ManifestSha256, archive SHA256 $($runtime.package.sha256)."
Write-Host "Probe directory $root."

$config = Join-Path $root 'NuGet.config'
$offline = Test-Path -LiteralPath $DependencySource -PathType Container
$source = if ($offline) { (Resolve-Path -LiteralPath $DependencySource).Path } else { $DependencySource }
$sourceName = [Security.SecurityElement]::Escape($source)
@"
<configuration>
  <packageSources>
    <clear />
    <add key="candidate" value="feed" />
    <add key="dependencies" value="$sourceName" />
  </packageSources>
  <packageSourceMapping>
    <clear />
    <packageSource key="candidate">
      <package pattern="vc.Ifx" />
      <package pattern="vc.Ifx.Archiving" />
      <package pattern="vc.Ifx.Archiving.SevenZip" />
    </packageSource>
    <packageSource key="dependencies"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
"@ | Set-Content -LiteralPath $config

[xml] $versions = Get-Content -LiteralPath (Join-Path $PSScriptRoot '../../Directory.Packages.props') -Raw
$mauiVersion = $versions.SelectSingleNode('//PackageVersion[@Include="Microsoft.Maui.Core"]').Version
$testHostVersion = $versions.SelectSingleNode('//PackageVersion[@Include="Microsoft.AspNetCore.TestHost"]').Version
$properties = @(
    '-p:Configuration=Release', '-m:1', '-p:BuildInParallel=false', '-warnaserror',
    "-p:IfxPackageVersion=$($runtime.version)", "-p:ProbePlatform=$Consumer",
    "-p:MauiVersion=$mauiVersion", "-p:TestHostVersion=$testHostVersion"
)
$restore = @('--configfile', $config, '--packages', $packages, '--disable-parallel')
if ($offline) {
    $restore += '-p:NuGetAudit=false'
}
$project = Join-Path $projectDirectory 'Probe.csproj'
if ($Consumer -eq 'AspNetCore') {
    Copy-ProbeFiles 'AspNetCore' $projectDirectory
} else {
    Copy-ProbeFiles 'Maui' $projectDirectory
    Copy-ProbeFiles 'MauiShared' $projectDirectory
}

Push-Location -LiteralPath $root
try {
    Invoke-DotNet (@('restore', $project) + $restore + $properties)
    $restored = Join-Path $packages "vc.ifx/$($runtime.version.ToLowerInvariant())/vc.ifx.$($runtime.version.ToLowerInvariant()).nupkg"
    foreach ($entry in $runtimePackages) {
        $id = $entry.id.ToLowerInvariant()
        $version = $entry.version.ToLowerInvariant()
        $selected = Join-Path $packages "$id/$version/$id.$version.nupkg"
        if ((Get-Hash $selected) -cne $entry.package.sha256) { throw "Restore selected a different $id archive." }
    }

    $assets = Get-Content -LiteralPath (Join-Path $projectDirectory 'obj/project.assets.json') -Raw | ConvertFrom-Json -AsHashtable
    if ($assets.libraries.Values.type -contains 'project') { throw 'The consumer restored a project reference.' }
    $rid = switch ($Consumer) { 'WindowsMaui' { 'win-x64' } 'AndroidMaui' { 'android-x64' } }
    $graphs = @($assets.targets.Keys | Where-Object { if ($rid) { $_.EndsWith("/$rid", [StringComparison]::Ordinal) } else { -not $_.Contains('/') } })
    if ($graphs.Count -ne 1) { throw 'Expected one restored consumer runtime graph.' }
    $graph = $assets.targets[$graphs[0]]
    $asset = @($graph["vc.Ifx/$($runtime.version)"].runtime.Keys | Where-Object { $_ -cmatch '/Ifx\.dll$' })
    $expectedAsset = switch ($Consumer) {
        'AspNetCore' { '^lib/net10\.0/Ifx\.dll$' }
        'WindowsMaui' { '^lib/net10\.0-windows[0-9.]+/Ifx\.dll$' }
        'AndroidMaui' { '^lib/net10\.0-android[0-9.]+/Ifx\.dll$' }
    }
    if ($asset.Count -ne 1 -or $asset[0] -cnotmatch $expectedAsset) { throw 'Restore selected an unexpected vc.Ifx target asset.' }
    $asset = $asset[0]
    Write-Host "Restored $($runtime.package.file) as $asset."
    if ($Consumer -eq 'AndroidMaui' -and @($graph.Values | Where-Object { $_['frameworkReferences'] -contains 'Microsoft.AspNetCore.App' }).Count) {
        throw 'The Android runtime graph requests Microsoft.AspNetCore.App.'
    }

    Invoke-DotNet (@('publish', $project, '--no-restore', '-o', $output) + $properties)
    $assembly = Join-Path $output 'Probe.dll'
    $selectedDll = Join-Path (Split-Path $restored -Parent) $asset
    if ($Consumer -eq 'AndroidMaui') {
        $apk = @(Get-ChildItem -LiteralPath $output -File -Filter '*-Signed.apk')
        if ($apk.Count -ne 1) { throw 'Expected one signed Android APK after trimmed Release publish.' }
        Write-Host "Trimmed Android Release APK $($apk[0].FullName), SHA256 $(Get-Hash $apk[0].FullName)."
        if ($env:GITHUB_ENV) { "IFX_ANDROID_PROBE_APK=$($apk[0].FullName)" >> $env:GITHUB_ENV }

        $managedDirectory = Join-Path $root 'android-managed'
        Copy-ProbeFiles 'AndroidManaged' $managedDirectory
        Copy-ProbeFiles 'MauiShared' $managedDirectory
        $diagnosticSource = $graph.Keys | Where-Object { $_ -like 'System.Diagnostics.DiagnosticSource/*' }
        $diagnosticSourceVersion = if ($diagnosticSource) { $diagnosticSource.Split('/')[1] } else { '' }
        $managedProject = Join-Path $managedDirectory 'Probe.csproj'
        $managedOutput = Join-Path $root 'android-managed-output'
        $managedProperties = $properties + @("-p:IfxAndroidAsset=$selectedDll", "-p:DiagnosticSourceVersion=$diagnosticSourceVersion")
        Invoke-DotNet (@('restore', $managedProject) + $restore + $managedProperties)
        Invoke-DotNet (@('publish', $managedProject, '--no-restore', '-o', $managedOutput) + $managedProperties)
        $assembly = Join-Path $managedOutput 'Probe.dll'
        $output = $managedOutput
        Write-Host 'Exercising the managed callback from the Android asset on the desktop .NET runtime.'
    }

    $archive = [IO.Compression.ZipFile]::OpenRead($archivePath)
    try {
        $stream = $archive.GetEntry($asset).Open()
        try { $digest = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($stream)).ToLowerInvariant() }
        finally { $stream.Dispose() }
    } finally {
        $archive.Dispose()
    }
    if ((Get-Hash (Join-Path $output 'Ifx.dll')) -cne $digest) { throw 'The runnable Ifx.dll differs from the selected archive asset.' }
    Write-Host "Runnable Ifx.dll matches archive asset SHA256 $digest."

    if ($Consumer -eq 'AspNetCore') {
        Invoke-DotNet @('exec', $assembly)
    } else {
        Test-MauiCallback $assembly (Join-Path $root 'maui-report.log')
        if ($Consumer -eq 'WindowsMaui') {
            Test-MauiCallback $assembly (Join-Path $root 'windows-maui-report.log') -NativeWindows
        }
    }
} finally {
    Pop-Location
}
