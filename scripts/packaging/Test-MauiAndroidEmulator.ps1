#Requires -Version 7.0
[CmdletBinding()]
param([Parameter(Mandatory)][string] $Apk)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$package = 'dev.visionarycoder.ifx.mauismoke'
$apkPath = (Resolve-Path -LiteralPath $Apk).Path

function Invoke-Adb([string[]] $Arguments) {
    & adb @Arguments
    if ($LASTEXITCODE -ne 0) { throw "adb failed ($LASTEXITCODE): $($Arguments -join ' ')" }
}

function Wait-MauiLog([string] $Expected) {
    for ($attempt = 0; $attempt -lt 45; $attempt++) {
        $messages = @(Invoke-Adb @('logcat', '-d', '-v', 'raw', '-s', 'IfxMauiSmoke:I'))
        if ($Expected -cin $messages) { return $messages }
        Start-Sleep -Seconds 1
    }

    throw "Android MAUI probe did not log '$Expected'. Probe messages: $($messages -join ' | ')"
}

$startup = 'MAUI startup completed.'
$callback = 'Critical AppDomain ProbeManagedException terminating=True redacted=True'
$launch = @('shell', 'am', 'start', '-a', 'android.intent.action.MAIN', '-c', 'android.intent.category.LAUNCHER', '-p', $package)
Invoke-Adb @('install', '-r', $apkPath)
Invoke-Adb @('logcat', '-c')
Invoke-Adb ($launch + '-W')
$null = Wait-MauiLog $startup

Invoke-Adb @('shell', 'am', 'force-stop', $package)
Invoke-Adb @('logcat', '-c')
Invoke-Adb ($launch + @('--ez', 'ifxCrashProbe', 'true'))
$messages = @(Wait-MauiLog $callback)
if ($startup -cnotin $messages -or @($messages | Where-Object { $_ -clike 'Critical AppDomain *' }).Count -ne 1) {
    throw "Expected Android MAUI startup and one redacted terminal report. Probe messages: $($messages -join ' | ')"
}
Write-Host 'The trimmed Android package started in MAUI and logged one redacted terminal exception on the emulator.'
