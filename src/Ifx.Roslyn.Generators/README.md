---
title: "Ifx.Roslyn.Generators"
doc_type: readme
status: active
last_updated: 2027-01-02
---

# Ifx.Roslyn.Generators

`Ifx.Roslyn.Generators` contains source generators that turn explicit framework annotations into compile-time artifacts. The package keeps generated code deterministic and discoverable while avoiding runtime reflection for repetitive framework plumbing.

The [endpoint generator](Endpoints/MinimalEndpointGenerator.cs) lives under `Endpoints/`. The runtime project links the marker sources from `Attributes/`. Public marker attributes are defined in the `Ifx` runtime package under the `vc.Ifx.Roslyn.Generators.Attributes` namespace. Application projects reference `Ifx` for those attributes; the generator package supplies only compiler-time generation.

## Minimal endpoints

Reference the `Ifx` package normally for runtime types and marker attributes. Add `Ifx.Roslyn.Generators` as a compiler analyzer dependency with `PrivateAssets="all"`. The compiler package targets netstandard2.0/C# 14 and reads attribute metadata without loading the net10 marker assembly. In an ASP.NET Core 10 application:

```csharp
using vc.Ifx.Generated;
using vc.Ifx.Roslyn.Generators.Attributes;

var app = WebApplication.CreateBuilder(args).Build();
app.MapGeneratedIfxEndpoints();
app.Run();

internal static class HealthEndpoints
{
    [GenerateEndpoint("/health", "GET", Name = "ReadHealth",
        Summary = "Read service health", Tags = new[] { "Health" })]
    internal static string Read(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return "healthy";
    }
}
```

Handlers must be accessible static, non-generic, non-overloaded methods. Registration passes the original delegate, preserving method and parameter metadata. ASP.NET owns binding, DI, cancellation, responses and exception handling. Configure authorization and OpenAPI services normally; the generator does not invent policies, serializers or middleware.

The internal registry is deterministic and called explicitly once per builder, including route groups. Discovery uses no runtime reflection or assembly scanning. Invalid declarations and every duplicate-group participant are omitted with error diagnostics, never silently selected.

The [v1 contract](../../docs/roslyn/minimal-api-generator-contract.md) defines supported shapes and VC2000-VC2007 diagnostics. The compiler-only Routing 2.3.12 parser and dependency closure ship privately beside the generator, with a validation adapter for modern double catch-alls. Emitted route text remains unchanged. Host Roslyn binaries and runtime `lib` assets are not shipped in the compiler package.

## Existing generators

- Enumeration generation preserves both historical marker namespaces and defaults. Values must fit the Int32 base contract; `VC2200` reports an out-of-range member instead of crashing. Keyword fields are escaped and hint names include namespaces.
- Interceptors preserve attribute aliases and defaults. Regression tests cover null service arrays, unmanaged constraints, namespace-qualified hint names and a derived method hiding a base property, alongside ordinary interface members and Task/ValueTask returns.
- Mapper generation is opt-in via `[GenerateMapper(typeof(Target))]` on a source class, producing a reflection-free static `Map(source)` method in `vc.Ifx.Generated.Mappers`. `Bidirectional = true` also generates the reverse direction. The generator uses public getters and setters on instance properties and skips indexers. Each source-to-target direction is emitted once. Colliding mapper names receive numbered suffixes ordered by fully qualified type names. `[MapFrom("Name")]` redirects a target property to a differently named source member and `[MapIgnore]` excludes it. Unmatched or type-mismatched writable members report `VC2100`.

## Verification

Run the [framework tests](../../tests/README.md) to verify generator output, diagnostics and endpoint integration.
