#Requires -Version 7.0
param([string] $Root = (Get-Location).Path)
$ErrorActionPreference = 'Stop'
$Root = (Resolve-Path -LiteralPath $Root).Path
$errorsFound = [Collections.Generic.List[string]]::new()
$types = foreach ($file in Get-ChildItem -LiteralPath $Root -Filter *.cs -Recurse -File) {
    $path = [IO.Path]::GetRelativePath($Root, $file.FullName).Replace('\','/')
    if ($path -match '(^|/)(bin|obj|node_modules|test-results|artifacts|\.git)/') { continue }
    $dir = $file.Directory
    while ($dir) {
        $project = @($dir.GetFiles('*.csproj'))
        if ($project.Count -or [IO.Path]::GetRelativePath($Root, $dir.FullName) -eq '.') { break }
        $dir = $dir.Parent
    }
    if ($project.Count -eq 1) {
        [xml] $xml = Get-Content -LiteralPath $project[0].FullName -Raw
        $prefix = $xml.SelectSingleNode('//RootNamespace').InnerText
        if (!$prefix) { $prefix = 'vc.' + $project[0].BaseName }
        $sub = [IO.Path]::GetRelativePath($dir.FullName, $file.DirectoryName)
        $isTooling = $project[0].BaseName -like 'Ifx.Roslyn.*'
        $isTest = $xml.SelectSingleNode('//IsTestProject').InnerText -eq 'true' -or $path -match '^tests/'
        if (!$isTest -and !$isTooling -and $sub -match '(^|[\\/])(Primitives|Helpers|Utilities|Providers|Extensions|Abstractions)([\\/]|$)') {
            $errorsFound.Add("$path requires a capability folder")
        }
        if ($sub -ne '.') { $prefix += '.' + $sub.Replace('\','.').Replace('/','.') }
    } elseif ($path -cmatch '^samples/components/(.+)/[^/]+\.cs$') {
        $prefix = 'vc.Agentic.Samples.Components.' + $Matches[1].Replace('/','.')
    } else { $errorsFound.Add("$path has no unique owning project"); continue }
    $source = [IO.File]::ReadAllText($file.FullName)
    $unit = [Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText($source).GetRoot()
    if (!$unit.Members.Count -and ($unit.AttributeLists.Count -or ($unit.Usings.Count -and !@($unit.Usings | Where-Object { !$_.GlobalKeyword.Text }).Count))) { continue }
    if ($unit.Members.Count -and !@($unit.Members | Where-Object { $_ -isnot [Microsoft.CodeAnalysis.CSharp.Syntax.GlobalStatementSyntax] }).Count) { continue }
    $ns = $unit.Members[0]
    if ($unit.Members.Count -ne 1 -or $ns -isnot [Microsoft.CodeAnalysis.CSharp.Syntax.FileScopedNamespaceDeclarationSyntax] -or !$prefix.StartsWith('vc.') -or $ns.Name.ToString() -cne $prefix) {
        $errorsFound.Add("$path requires file-scoped namespace $prefix"); continue
    }
    if ($ns.Members.Count -ne 1 -or !($ns.Members[0] -is [Microsoft.CodeAnalysis.CSharp.Syntax.BaseTypeDeclarationSyntax] -or $ns.Members[0] -is [Microsoft.CodeAnalysis.CSharp.Syntax.DelegateDeclarationSyntax])) {
        $errorsFound.Add("$path requires one top-level type"); continue
    }
    $type = $ns.Members[0]
    $parameters = @($type.TypeParameterList.Parameters | ForEach-Object { if ($_){ $_.Identifier.ValueText } })
    [pscustomobject]@{ Path=$path; File=$file.BaseName; Key="$prefix.$($type.Identifier.ValueText)"; Name=$type.Identifier.ValueText
        Arity=$parameters.Count; Parameters=$parameters; Partial=($type.Modifiers.Text -contains 'partial') }
}
foreach ($group in $types | Group-Object Key -CaseSensitive) {
    $variants = @($group.Group | Group-Object Arity)
    foreach ($variant in $variants) {
        $first = $variant.Group[0]
        if ($variant.Count -gt 1 -and @($variant.Group | Where-Object { !$_.Partial }).Count) {
            $errorsFound.Add("$($first.Key) has a non-partial declaration in multiple files")
        }
        $stem = $first.Name
        if ($variants.Count -gt 1 -and $first.Arity) {
            $stem += if ($first.Arity -eq 1) { 'OfT' } else { 'Of' + ($first.Parameters -join 'And') }
        }
        if (@($variant.Group | Where-Object File -CEQ $stem).Count -ne 1) { $errorsFound.Add("$($first.Key) requires one $stem.cs") }
        foreach ($item in $variant.Group) {
            if ($item.File -ceq $stem) { continue }
            if ($item.Partial -and $first.Partial -and $item.File -cmatch ('^' + [regex]::Escape($stem) + '\.[A-Z]\w*$')) { continue }
            $errorsFound.Add("$($item.Path) should be $stem.cs")
        }
    }
}
if ($errorsFound.Count) { throw ($errorsFound -join [Environment]::NewLine) }
if (!$types) { throw 'No owned C# types found.' }
Write-Output "Validated $($types.Count) C# declarations."