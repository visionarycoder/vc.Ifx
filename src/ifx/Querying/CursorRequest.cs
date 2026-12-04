namespace vc.Ifx.Querying;

public sealed record CursorRequest(int Size, string? After = null);
