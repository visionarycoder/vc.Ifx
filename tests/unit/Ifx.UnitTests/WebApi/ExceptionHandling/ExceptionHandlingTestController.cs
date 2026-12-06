using Microsoft.AspNetCore.Mvc;

namespace vc.Ifx.UnitTests.WebApi.ExceptionHandling;

[ApiController]
[Route("/standalone-exception-test/controller")]
public sealed class ExceptionHandlingTestController : ControllerBase
{
    [HttpGet]
    public string Get() => throw new InvalidOperationException("private diagnostic");
}
