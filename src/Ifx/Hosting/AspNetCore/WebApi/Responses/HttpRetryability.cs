namespace vc.Ifx.Hosting.AspNetCore.WebApi.Responses;

/// <summary>Describes status transience without asserting that an operation is safe to replay.</summary>
public enum HttpRetryability
{
    /// <summary>No generic retry is recommended.</summary>
    NeverByDefault,
    /// <summary>A transient failure is possible; replay still requires application policy.</summary>
    PotentiallyTransient
}
