using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Hosting;
using transaction_monitoring_api.Application.Common.Models;
using NotFoundException = transaction_monitoring_api.Application.Common.Exceptions.NotFoundException;
using ValidationException = transaction_monitoring_api.Application.Common.Exceptions.ValidationException;

namespace transaction_monitoring_api.Web.Infrastructure;

/// <summary>
/// Translates application-layer exceptions into the canonical <see cref="Result"/>
/// envelope so failure responses share the exact wire shape emitted by
/// <c>ApiEnvelopeEndpointFilter</c> on success. Unknown exceptions become a
/// generic 500 in production and surface the exception message in development.
/// </summary>
public sealed class ApiResultExceptionHandler : IExceptionHandler
{
    private readonly IHostEnvironment _env;

    public ApiResultExceptionHandler(IHostEnvironment env) => _env = env;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, envelope) = exception switch
        {
            ValidationException ve => (
                StatusCodes.Status400BadRequest,
                Result.Fail(
                    "One or more validation failures occurred.",
                    ve.Errors
                        .SelectMany(kvp => kvp.Value.Select(msg => new ApiError(msg, kvp.Key)))
                        .ToList())),
            NotFoundException ne => (
                StatusCodes.Status404NotFound,
                Result.Fail(ne.Message, [new ApiError(ne.Message)])),
            _ => (
                StatusCodes.Status500InternalServerError,
                Result.Fail(
                    _env.IsDevelopment() ? exception.Message : "An unexpected error occurred.",
                    _env.IsDevelopment() ? [new ApiError(exception.ToString())] : []))
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(envelope, cancellationToken);
        return true;
    }
}
