namespace transaction_monitoring_api.Application.Common.Models;

/// <summary>
/// Standard API response envelope. Every HTTP response — success or failure — is
/// serialised through <see cref="Result{T}"/> so clients can rely on a single wire
/// shape. Wrapping happens at the endpoint boundary via <c>ApiEnvelopeEndpointFilter</c>
/// and <c>ApiResultExceptionHandler</c>; handlers and MediatR pipelines continue to
/// return raw domain types.
/// </summary>
public sealed class Result<T>
{
    public bool IsSuccess { get; init; }

    public T? Data { get; init; }

    public string? Message { get; init; }

    public IReadOnlyList<ApiError> Errors { get; init; } = [];

    public static Result<T> Ok(T data, string? message = null)
        => new() { IsSuccess = true, Data = data, Message = message };

    public static Result<T> Fail(string message, IReadOnlyList<ApiError>? errors = null)
        => new() { IsSuccess = false, Message = message, Errors = errors ?? [] };
}

/// <summary>
/// Non-generic convenience factory. Produces a <see cref="Result{T}"/> with
/// <c>T = object?</c> and <c>Data = null</c> so void-style responses still carry
/// the canonical four envelope fields.
/// </summary>
public static class Result
{
    public static Result<object?> Ok(string? message = null)
        => Result<object?>.Ok(null, message);

    public static Result<object?> Fail(string message, IReadOnlyList<ApiError>? errors = null)
        => Result<object?>.Fail(message, errors);
}

/// <summary>
/// Individual error detail carried in <see cref="Result{T}.Errors"/>. <see cref="Field"/>
/// is populated for validation failures (the offending request property) and left null
/// for resource-level errors.
/// </summary>
public sealed record ApiError(string Message, string? Field = null);
