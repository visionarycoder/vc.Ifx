# Shared Roslyn Contracts

DiagnosticIds, ProjectType, Layer, and VolatilityLevel reside in the vc.Ifx.Roslyn.Core
namespace and project root. Analyzers, generators, code fixes, and reporting consume this
shared parent without referencing sibling implementation projects.
