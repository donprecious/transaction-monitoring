using System.Collections.Concurrent;
using System.Reflection;
using transaction_monitoring_api.Application.Common.Models;

namespace transaction_monitoring_api.Web.Infrastructure;

/// <summary>
/// Wraps the return value of every endpoint handler in the canonical
/// <see cref="Result{T}"/> envelope so the API emits a single, consistent wire shape
/// for successful responses. Failures travel through <c>ApiResultExceptionHandler</c>
/// instead and are produced in the same shape.
/// </summary>
/// <remarks>
/// Handlers that return <see cref="Unit"/> (or nothing) are wrapped with
/// <c>Result.Ok()</c>, yielding <c>data: null</c> rather than a 204 No Content — the
/// wire contract always carries the four envelope fields.
/// </remarks>
internal sealed class ApiEnvelopeEndpointFilter : IEndpointFilter
{
    private static readonly ConcurrentDictionary<Type, MethodInfo> OkMethodCache = new();

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var value = await next(context);

        if (value is null || value is Unit)
        {
            return TypedResults.Ok(Result.Ok());
        }

        var envelope = WrapAsResult(value);
        return TypedResults.Ok(envelope);
    }

    private static object WrapAsResult(object value)
    {
        var valueType = value.GetType();
        var okMethod = OkMethodCache.GetOrAdd(valueType, static t =>
        {
            var resultType = typeof(Result<>).MakeGenericType(t);
            return resultType.GetMethod(
                nameof(Result<object>.Ok),
                BindingFlags.Public | BindingFlags.Static,
                binder: null,
                types: [t, typeof(string)],
                modifiers: null)!;
        });

        return okMethod.Invoke(null, [value, null])!;
    }
}
