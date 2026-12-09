#Requires -Version 7.0
[CmdletBinding()]
param([Parameter(Mandatory)][string] $BaselineRoot)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$repositoryRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$baseline = (Resolve-Path -LiteralPath $BaselineRoot).Path
if ($baseline -eq $repositoryRoot) { throw 'Use a separate checkout for the API baseline.' }
$project = 'src/Ifx/Ifx.csproj'

function Get-IfxVersion([string] $Root) {
    $properties = [xml](Get-Content -LiteralPath (Join-Path $Root 'Directory.Build.props') -Raw)
    return [version]($properties.SelectSingleNode('/Project/PropertyGroup/VersionPrefix').InnerText)
}

$baselineVersion = Get-IfxVersion $baseline
$candidateVersion = Get-IfxVersion $repositoryRoot
if ($candidateVersion.Major -gt $baselineVersion.Major) {
    Write-Host "Ifx $candidateVersion starts a new major version after the $baselineVersion baseline."
    return
}

Push-Location -LiteralPath $baseline
try {
    New-Item -ItemType Directory -Force '.nupkgs' | Out-Null
    ./scripts/Invoke-FrameworkTests.ps1 -Project $project -BuildOnly -Configuration Release -WarningsAsErrors
    if ($LASTEXITCODE -ne 0) { throw 'Could not build the Ifx API baseline.' }
}
finally { Pop-Location }

$targets = Join-Path $PSScriptRoot 'IfxApiCompatibility.targets'
Push-Location -LiteralPath $repositoryRoot
try {
    foreach ($framework in @('net10.0', 'net10.0-windows')) {
        Write-Host "Checking Ifx $candidateVersion ($framework) against $baselineVersion."
        dotnet msbuild $project -nologo -t:ValidateIfxApiCompatibility -m:1 -p:BuildInParallel=false `
            -p:Configuration=Release -p:BuildProjectReferences=false -warnaserror `
            "-p:TargetFramework=$framework" "-p:IfxApiBaselineRoot=$baseline" "-p:IfxApiBaselineVersion=$baselineVersion" `
            "-p:CustomAfterMicrosoftCommonTargets=$targets"
        if ($LASTEXITCODE -ne 0) { throw "Ifx API compatibility failed for $framework." }
    }
}
finally { Pop-Location }
