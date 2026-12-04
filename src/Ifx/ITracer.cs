namespace vc.Ifx;

public interface ITracer
{
    ISpan StartSpan(string name);
}