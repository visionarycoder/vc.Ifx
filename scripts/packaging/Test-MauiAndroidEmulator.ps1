#Requires -Version 7.0
[CmdletBinding()]
param([Parameter(Mandatory)][string] $Apk)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$apkPath = (Resolve-Path -LiteralPath $Apk).Path
$sdk = $env:ANDROID_HOME ?? $env:ANDROID_SDK_ROOT
if (-not $sdk) { throw 'Set ANDROID_HOME to the SDK containing Android build tools.' }
$aaptName = if ($IsWindows) { 'aapt.exe' } else { 'aapt' }
$aapt = Get-ChildItem -LiteralPath (Join-Path $sdk 'build-tools') -Recurse -File -Filter $aaptName |
    Sort-Object FullName -Descending | Select-Object -First 1
if (-not $aapt) { throw 'The Android SDK does not contain aapt.' }
$metadata = (& $aapt.FullName dump badging $apkPath) -join "`n"
if ($LASTEXITCODE -ne 0) { throw 'Could not read the Android package metadata.' }
$package = [regex]::Match($metadata, "(?m)^package: name='([^']+)'").Groups[1].Value
$activity = [regex]::Match($metadata, "(?m)^launchable-activity: name='([^']+)'").Groups[1].Value
if (-not $package -or -not $activity) { throw 'The APK must declare a package and a launcher activity.' }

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
$launch = @('shell', 'am', 'start', '-a', 'android.intent.action.MAIN', '-c', 'android.intent.category.LAUNCHER', '-n', "$package/$activity")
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
