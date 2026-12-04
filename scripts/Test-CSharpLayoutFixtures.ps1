#Requires -Version 7.0
$ErrorActionPreference = 'Stop'
$root = [IO.Directory]::CreateTempSubdirectory('csharp-layout-').FullName
$check = Join-Path $PSScriptRoot 'Test-CSharpLayout.ps1'
function ExpectFailure([string] $message) {
    try { & $check -Root $root }
    catch { if ($_.Exception.Message.Contains($message)) { return }; throw }
    throw "Expected layout check to reject $message"
}
try {
    Set-Content "$root/Example.csproj" '<Project><PropertyGroup><RootNamespace>vc.Example</RootNamespace></PropertyGroup></Project>'
    $null = New-Item -ItemType Directory -Path "$root/Primitives"
    Set-Content "$root/Primitives/Month.cs" 'namespace vc.Example.Primitives; public class Month {}'
    ExpectFailure 'requires a capability folder'
    Remove-Item -LiteralPath "$root/Primitives/Month.cs"
    Set-Content "$root/Identity.cs" 'namespace vc.Example; public class Identity<TOwner> { class Nested {} }'
    & $check -Root $root
    Rename-Item "$root/Identity.cs" 'IdentityOfT.cs'
    ExpectFailure 'requires one Identity.cs'
    Set-Content "$root/Identity.cs" 'namespace vc.Example; public class Identity {}'
    & $check -Root $root
    Set-Content "$root/QuerySpecOfT.cs" 'namespace vc.Example; public class QuerySpec<T> {}'
    Set-Content "$root/QuerySpecOfTAndTResult.cs" 'namespace vc.Example; public class QuerySpec<T,TResult> {}'
    & $check -Root $root
    $null = New-Item -Type Directory -Path "$root/Keys"
    Move-Item -LiteralPath "$root/Identity.cs" -Destination "$root/Keys/Identity.cs"
    ExpectFailure 'requires file-scoped namespace vc.Example.Keys'
    Set-Content "$root/Keys/Identity.cs" 'namespace vc.Example.Keys; public class Identity {}'
    Rename-Item "$root/IdentityOfT.cs" 'Identity.cs'
    & $check -Root $root
    Set-Content "$root/Keys/Identity.cs" 'namespace vc.Example.Keys; class Identity {} class Other {}'
    ExpectFailure 'requires one top-level type'
    Set-Content "$root/Keys/Identity.cs" 'namespace vc.Example.Keys; partial class Identity {}'
    Set-Content "$root/Keys/Identity.Serialization.cs" 'namespace vc.Example.Keys; partial class Identity {}'
    & $check -Root $root
    Set-Content "$root/Keys/Identity.cs" 'namespace vc.Example.Keys; class Identity {}'
    ExpectFailure 'non-partial declaration'
    Set-Content "$root/Keys/Identity.cs" 'namespace vc.Example.keys; partial class Identity {}'
    ExpectFailure 'requires file-scoped namespace vc.Example.Keys'
} finally {
    [IO.Directory]::Delete($root, $true)
}
