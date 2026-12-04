using vc.Ifx.Text;

namespace vc.Ifx.Errors;

public record Error(string Name, Code<Error> Code, string Description, IsRecoverableError IsRecoverableError);
