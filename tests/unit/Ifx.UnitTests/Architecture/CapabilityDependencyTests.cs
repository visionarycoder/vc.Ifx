using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace vc.Ifx.UnitTests.Architecture;

[TestClass]
public sealed class CapabilityDependencyTests
{
    private static readonly string[] Foundations = ["Finance", "Identification", "Numerics", "Temporal", "Text"];

    [TestMethod]
    public void CompiledReferencesRespectCapabilityBoundaries()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName, "vc.Ifx.slnx")))
            root = root.Parent;
        Assert.IsNotNull(root);
        var source = Path.Combine(root.FullName, "src", "Ifx");
        var trees = Directory.EnumerateFiles(source, "*.cs", SearchOption.AllDirectories)
            .Where(path => !Path.GetRelativePath(source, path).Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj"))
            .Select(path => CSharpSyntaxTree.ParseText(File.ReadAllText(path), path: path)).ToArray();
        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
            .Where(path => Path.GetFileName(path) != "Ifx.dll").Select(path => MetadataReference.CreateFromFile(path));
        var globals = CSharpSyntaxTree.ParseText("""
            global using System;
            global using System.Collections.Generic;
            global using System.Diagnostics.CodeAnalysis;
            global using System.Globalization;
            global using System.IO;
            global using System.Linq;
            global using System.Net.Http;
            global using System.Numerics;
            global using System.Text.Json.Serialization;
            global using System.Threading;
            global using System.Threading.Tasks;
            """);
        var compilation = CSharpCompilation.Create("BoundaryCheck", trees.Append(globals), references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var errors = new SortedSet<string>();
        foreach (var tree in trees)
        {
            var path = Path.GetRelativePath(source, tree.FilePath).Replace('\\', '/');
            var owner = path.Split('/')[0];
            if (owner is "Hosting" or "Proxy") continue;
            var model = compilation.GetSemanticModel(tree);
            foreach (var name in tree.GetRoot().DescendantNodes().OfType<SimpleNameSyntax>())
            {
                if (name.Ancestors().Any(node => node is UsingDirectiveSyntax)) continue;
                var symbol = model.GetSymbolInfo(name).Symbol;
                if (symbol == null || symbol is INamespaceSymbol) continue;
                var dependency = symbol.ContainingNamespace?.ToDisplayString();
                if (dependency != null && !Allowed(path, dependency))
                    errors.Add($"{path} references {dependency}");
            }
        }
        Assert.AreEqual(0, errors.Count, string.Join(Environment.NewLine, errors));
    }

    [TestMethod]
    [DataRow("Finance/Money.cs", "vc.Ifx.Numerics", true)]
    [DataRow("Numerics/Quantity.cs", "vc.Ifx.Finance", false)]
    [DataRow("Text/Code.cs", "System.IO", false)]
    [DataRow("Temporal/Month.cs", "System.Net.Http", false)]
    [DataRow("Identification/Identity.cs", "Azure.Core", false)]
    [DataRow("Secrets/Secret.cs", "vc.Ifx.Proxy.Interceptors.Logging", false)]
    [DataRow("Storage/Blob/Adapter.cs", "Azure.Storage.Blobs", true)]
    [DataRow("Storage/Contract.cs", "Azure.Storage.Blobs", false)]
    [DataRow("Secrets/Secret.cs", "vc.Ifx.Hosting.AspNetCore", false)]
    public void DependencyRulesAreDirectional(string path, string dependency, bool allowed)
        => Assert.AreEqual(allowed, Allowed(path, dependency));

    private static bool Allowed(string path, string dependency)
    {
        var owner = path.Split('/')[0];

        bool In(string prefix) => dependency == prefix || dependency.StartsWith(prefix + ".", StringComparison.Ordinal);

        if (Foundations.Contains(owner))
            return dependency == "vc.Ifx" || In("vc.Ifx." + owner) ||
                owner == "Finance" && In("vc.Ifx.Numerics") ||
                In("System") && !In("System.IO") && !In("System.Net") && !In("System.Data");
        if (In("vc.Ifx.Proxy.Interceptors") || In("vc.Ifx.Hosting")) return false;
        if (In("Azure") || In("Amazon") || In("FluentFTP") || In("RabbitMQ") ||
            In("Confluent") || In("Microsoft.EntityFrameworkCore") || In("Microsoft.Extensions.Configuration.AzureAppConfiguration"))
            return path.Split('/').Length >= 3 && path.Split('/')[1] is
                "Azure" or "Blob" or "Ftp" or "Queue" or "S3" or "Table" or "ServiceBus" or "Kafka" or "RabbitMQ" or "EntityFrameworkCore";
        return true;
    }
}
