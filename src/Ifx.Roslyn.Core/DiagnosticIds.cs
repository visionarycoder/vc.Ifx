namespace vc.Ifx.Roslyn.Core;

/// <summary>
/// Diagnostic IDs grouped by framework rule family.
/// </summary>
public static class DiagnosticIds
{
    // Infrastructure and vault rules (VC3100-VC3199)
    public const string Vbd100VaultSingleVolatility = "VC3100";
    public const string VaultTypeLeakageRule = "VC3101";
    public const string InfrastructureDomainDependencyRule = "VC3102";

    // Manager rules (VC3200-VC3299)
    public const string ManagerBusinessLogicRule = "VC3200";
    public const string ManagerToManagerCallRule = "VC3201";
    public const string ManagerAccessDependencyRule = "VC3202";

    // Engine rules (VC3300-VC3399)
    public const string EngineStateRule = "VC3300";
    public const string Vbd301EngineCannotDependOnManager = "VC3301";

    // Access rules (VC3400-VC3499)
    public const string AccessToAccessDependencyRule = "VC3400";

    // Contract rules (VC3500-VC3599)
    public const string Vbd500ContractImmutable = "VC3500";
    public const string ContractServiceDependencyRule = "VC3501";

    // Dependency direction rules (VC3600-VC3699)
    public const string StableToVolatileDependencyRule = "VC3600";
    public const string InvalidLayerDependencyRule = "VC3601";
    public const string ForbiddenDependencyDirectionRule = "VC3602";

    // Service implementation rules (VC3700-VC3799)
    public const string ServiceToServiceDependencyRule = "VC3700";

    // Data access rules (VC3800-VC3899)
    public const string OrmServiceBoundaryRule = "VC3800";

    public const string IncorrectNamespaceForProject = "VC3900";

    // Unsafe input and injection rules (VC4000-VC4099)
    public const string Sec001SqlInjectionVector = "VC4001";
    public const string Sec002LoggingSqlInjectionVector = "VC4002";

    // Framework contracts and conventions (VC0001-VC0999)
    public const string Ifx001ProxyContractSignature = "VC0001";
    public const string Ifx002RefactorRequired = "VC0002";
    public const string UnusedPrivateMemberRule = "VC0003";
    public const string UnusedTypeRule = "VC0004";
    public const string ControllerAttributeOrderRule = "VC0005";
    public const string SingleClassPerFileRule = "VC0006";

    // Complexity and size limits (VC1600-VC1699)
    public const string MethodStatementLimitRule = "VC1600";
    public const string MethodParameterLimitRule = "VC1601";
    public const string BlockNestingLimitRule = "VC1602";
    public const string Cq103TooManyLocals = "VC1603";
    public const string Cq104TooComplex = "VC1604";

    // Reliability rules (VC1200-1299)
    public const string AsyncVoidMethodAnalyzer = "VC1200";

    // Reliability rules (VC1300-1399)
    public const string SyncOverAsyncBlockingAnalyzer = "VC1300";

    // Naming/Design rules (VC1400-1499)
    public const string UnderscorePrefixedIdentifierAnalyzer = "VC1400";

    // Maintainability rules (VC1100-1199)
    public const string Ifx1100MethodNestingExceedsPolicy = "VC1100";

    // Interceptor-avoidance rules (VC1500-1599)
    public const string Ifx1500AvoidManualCaching = "VC1500";
    public const string Ifx1501AvoidManualRetryLoop = "VC1501";
    public const string Ifx1502AvoidManualJwtValidation = "VC1502";
}
