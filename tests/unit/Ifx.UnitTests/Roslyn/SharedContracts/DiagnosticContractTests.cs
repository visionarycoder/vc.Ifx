using System.Collections.Immutable;
using System.Globalization;
using System.Text.RegularExpressions;
using vc.Ifx.Roslyn.Analyzers.Rules;
using vc.Ifx.Roslyn.CodeFixes.Providers;
using Microsoft.CodeAnalysis;
using vc.Ifx.Roslyn.Core;
using vc.Ifx.Roslyn.Core.Diagnostics;

namespace vc.Ifx.UnitTests.Roslyn.SharedContracts;

[TestClass]
public sealed class DiagnosticContractTests
{
    [TestMethod]
    public void AnalyzerRuleIdsUseUniqueFourDigitNumbers()
    {
        var ids = typeof(DiagnosticIds).GetFields()
            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
            .Select(field => (string)field.GetRawConstantValue()!)
            .Concat(DiagnosticDescriptors.All.Select(rule => rule.Id))
            .ToArray();

        Assert.AreEqual(ids.Length, ids.Distinct(StringComparer.Ordinal).Count());
        Assert.IsTrue(ids.All(id => Regex.IsMatch(id, @"\AVC[0-9]{4}\z")));
    }

    [TestMethod]
    public void CatalogContainsOnlyStableOwnedPoliciesInIdOrder()
    {
        ImmutableArray<DiagnosticDescriptor> catalog = DiagnosticDescriptors.All;

        CollectionAssert.AreEqual(new[] { "VC1000", "VC1001" }, catalog.Select(rule => rule.Id).ToArray());
        Assert.AreEqual("VC1000", DiagnosticIdentifiers.DiagnosticReferenceRequiresDisposition);
        Assert.AreEqual("VC1001", DiagnosticIdentifiers.DiagnosticSuppressionRequiresJustification);
        Assert.AreEqual("Maintainability", DiagnosticCategories.Maintainability);
        Assert.AreEqual("DiagnosticId", DiagnosticPropertyNames.DiagnosticId);
        Assert.AreSame(DiagnosticDescriptors.DiagnosticReferenceRequiresDisposition, catalog[0]);
        Assert.AreSame(DiagnosticDescriptors.DiagnosticSuppressionRequiresJustification, catalog[1]);
        Assert.AreEqual(0, catalog.Clear().Length);
        Assert.AreEqual(2, DiagnosticDescriptors.All.Length);
    }

    [TestMethod]
    [DataRow("VC1000", "Diagnostic reference requires disposition", "Diagnostic '{0}' is referenced without an explicit disposition", DiagnosticSeverity.Info)]
    [DataRow("VC1001", "Diagnostic suppression requires justification", "Suppression for diagnostic '{0}' requires a justification", DiagnosticSeverity.Warning)]
    public void DescriptorMetadataMatchesCatalog(string id, string title, string message, DiagnosticSeverity severity)
    {
        DiagnosticDescriptor descriptor = DiagnosticDescriptors.All.Single(rule => rule.Id == id);

        Assert.AreEqual(title, descriptor.Title.ToString(CultureInfo.InvariantCulture));
        Assert.AreEqual(message, descriptor.MessageFormat.ToString(CultureInfo.InvariantCulture));
        Assert.AreEqual(severity, descriptor.DefaultSeverity);
        Assert.AreEqual("Maintainability", descriptor.Category);
        Assert.IsTrue(descriptor.IsEnabledByDefault);
        Assert.IsFalse(string.IsNullOrWhiteSpace(descriptor.Description.ToString(CultureInfo.InvariantCulture)));
        Assert.AreEqual($"https://github.com/visionarycoder/vc.Ifx/blob/main/docs/roslyn/diagnostic-catalog.md#{id.ToLowerInvariant()}", descriptor.HelpLinkUri);
        Assert.AreEqual(0, descriptor.CustomTags.Count());
    }

    [TestMethod]
    public void SharedDescriptorsPreserveExistingAnalyzerAndFixContracts()
    {
        ImmutableArray<DiagnosticDescriptor> existing = new DiagnosticDebtAnalyzer().SupportedDiagnostics;
        ImmutableArray<string> fixableIds = new DiagnosticDebtCodeFixProvider().FixableDiagnosticIds;

        foreach (DiagnosticDescriptor descriptor in DiagnosticDescriptors.All)
        {
            DiagnosticDescriptor consumer = existing.Single(rule => rule.Id == descriptor.Id);
            Assert.AreEqual(consumer.Title, descriptor.Title);
            Assert.AreEqual(consumer.MessageFormat, descriptor.MessageFormat);
            Assert.AreEqual(consumer.Category, descriptor.Category);
            Assert.AreEqual(consumer.DefaultSeverity, descriptor.DefaultSeverity);
            Assert.AreEqual(consumer.IsEnabledByDefault, descriptor.IsEnabledByDefault);
            Assert.AreEqual(consumer.Description, descriptor.Description);
            CollectionAssert.AreEqual(consumer.CustomTags.ToArray(), descriptor.CustomTags.ToArray());
            Assert.IsTrue(fixableIds.Contains(descriptor.Id));
        }
    }

    [TestMethod]
    [DataRow("CA1822")]
    [DataRow("CS0168")]
    [DataRow("VC1001")]
    public void DiagnosticPropertiesCarryReferencedIdWithoutChangingEmittedId(string referencedId)
    {
        foreach (DiagnosticDescriptor descriptor in DiagnosticDescriptors.All)
        {
            Diagnostic diagnostic = Diagnostic.Create(descriptor, Location.None,
                ImmutableDictionary<string, string?>.Empty.Add(DiagnosticPropertyNames.DiagnosticId, referencedId), referencedId);

            Assert.AreEqual(descriptor.Id, diagnostic.Id);
            Assert.AreEqual(referencedId, diagnostic.Properties["DiagnosticId"]);
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, descriptor.MessageFormat.ToString(CultureInfo.InvariantCulture), referencedId),
                diagnostic.GetMessage(CultureInfo.InvariantCulture));
            Assert.AreEqual(descriptor.DefaultSeverity, diagnostic.Severity);
        }
    }
}
