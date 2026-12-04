using vc.Ifx.Primitives;

namespace vc.Ifx.Errors;

public record Error(string Name, Code<Error> Code, string Description, IsRecoverableError IsRecoverableError);
