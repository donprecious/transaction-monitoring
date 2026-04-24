namespace transaction_monitoring_api.Application.Common.Exceptions;

/// <summary>
/// Raised by application handlers when a uniquely-identified resource cannot be found.
/// Translated to an HTTP 404 response by <c>ProblemDetailsExceptionHandler</c>.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException() : base() { }

    public NotFoundException(string message) : base(message) { }

    public NotFoundException(string name, object key)
        : base($"Entity \"{name}\" ({key}) was not found.") { }
}
