using System.Net.Http.Json;
using System.Text.Json;

namespace transaction_monitoring_api.Application.FunctionalTests.Infrastructure;

/// <summary>
/// Wire-compatible mirror of <c>Result&lt;T&gt;</c> used only by the functional test
/// suite. Duplicating the shape here (instead of referencing the Application type)
/// keeps the assertions black-box: if someone accidentally renames a property on
/// the real envelope, these tests will fail at deserialisation time.
/// </summary>
public sealed record ApiEnvelope<T>(
    bool IsSuccess,
    T? Data,
    string? Message,
    IReadOnlyList<ApiEnvelopeError> Errors);

public sealed record ApiEnvelopeError(string Message, string? Field);

internal static class HttpResponseMessageExtensions
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Reads the response body as an <see cref="ApiEnvelope{T}"/>. Uses
    /// <see cref="JsonSerializerDefaults.Web"/> to match the server's camelCase
    /// property naming.
    /// </summary>
    public static async Task<ApiEnvelope<T>> ReadEnvelopeAsync<T>(this HttpResponseMessage response)
    {
        var envelope = await response.Content.ReadFromJsonAsync<ApiEnvelope<T>>(Options);
        envelope.ShouldNotBeNull("response body did not deserialise to an ApiEnvelope<T>");
        return envelope;
    }
}
