namespace BlazorAppIntServer11.Common;

public class AppException : Exception
{
    public Severity Severity { get; }

    public AppException(string message, Severity severity = Severity.Warning) : base(message)
    {
        Severity = severity;
    }
}