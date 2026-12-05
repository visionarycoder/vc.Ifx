; Unshipped analyzer release
; VC1000 and VC1001 descriptor releases are tracked in Ifx.Roslyn.Core, their defining assembly.

### New Rules
Rule ID | Category | Severity | Notes
--------|----------|----------|-------
VC1100 | Maintainability | Warning | Ordinary method control-flow nesting exceeds the configured limit; ifx-control-nesting-v1.
VC1200 | Reliability | Warning | Async void methods outside recognized event-handler/override/interface shapes; code fix converts to async Task.
VC1300 | Reliability | Warning | Synchronous blocking on Task/ValueTask via Result, Wait, WaitAll, WaitAny, or GetAwaiter().GetResult(); no code fix.
VC1400 | Naming | Warning | Underscore-prefixed private fields, parameters, and locals; code fix renames without the prefix.
VC1500 | Ifx.Proxies | Disabled | Optional interceptor preference; direct Microsoft caching APIs are supported.
VC1501 | Ifx.Proxies | Disabled | Optional interceptor preference; retry implementation is application policy.
VC1502 | Ifx.Proxies | Disabled | Optional interceptor preference; direct token validation is supported.
VC1600 | CodeQuality | Warning | Legacy compatibility policy: at most 80 immediate body statements, not physical source lines.
VC1601 | CodeQuality | Warning | Legacy compatibility policy: at most 5 parameters.
VC1602 | CodeQuality | Warning | Legacy compatibility policy: at most 4 enclosing blocks; method body counts as one.
VC1603 | CodeQuality | Warning | Legacy compatibility policy: at most 10 variable declarators.
VC1604 | CodeQuality | Warning | Legacy compatibility syntax metric: at most 10; upstream CA1502 remains the active cyclomatic rule.
VC0001 | Design | Error | Proxy contracts must expose asynchronous signatures.
VC0002 | Refactoring | Warning | Members marked with refactor indicators should be addressed.
VC0003 | Design | Warning | Unused private members should be removed.
VC0004 | Design | Warning | Unused types should be removed.
VC0005 | Design | Info | Controller attributes should follow the framework ordering convention.
VC0006 | Design | Warning | Source files should contain one primary class.
VC4001 | Security | Error | SQL operations should avoid injection-prone construction.
VC4002 | Security | Error | Recognized controller input at logging sinks requires review; not SQL-safety certification.
VC3100 | Architecture.Volatility | Warning | A vault should represent one volatility boundary.
VC3101 | Architecture.Volatility | Warning | Vault types should not leak across boundaries.
VC3102 | Architecture.Volatility | Error | Infrastructure projects should not depend on domain projects.
VC3200 | Architecture | Warning | Manager layer methods should not contain business logic.
VC3201 | Architecture | Warning | Managers should not call other managers.
VC3202 | Architecture.Layers | Warning | Managers should not depend directly on Access projects.
VC3300 | Architecture | Warning | Engines should remain stateless.
VC3301 | Architecture | Error | Engines should not depend on managers.
VC3400 | Architecture | Warning | Access projects should not depend on other Access projects.
VC3500 | Architecture | Warning | Contracts should be immutable.
VC3501 | Architecture.Volatility | Error | Contract projects should not depend on Service projects.
VC3600 | Architecture.Volatility | Warning | Stable components should not depend on more volatile components.
VC3601 | Architecture.Layers | Warning | Layer dependencies should follow the approved direction.
VC3602 | Architecture | Warning | Forbidden dependency directions should be reported.
VC3700 | Architecture.Volatility | Warning | Service projects should not depend on other Service projects.
VC3800 | Architecture.Volatility | Warning | ORM projects should only be referenced by their Service project.
