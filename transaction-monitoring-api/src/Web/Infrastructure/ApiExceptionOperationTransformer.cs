using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace transaction_monitoring_api.Web.Infrastructure;

/// <summary>
/// Adds standard error responses to every OpenAPI operation. 400 Bad Request is added to all
/// operations because every request passes through <c>ValidationBehaviour</c> in the MediatR
/// pipeline, 500 covers unhandled failures surfaced by <c>ApiResultExceptionHandler</c>, and
/// 401/403 are added only to operations that carry <see cref="IAuthorizeData"/> metadata.
/// All failure payloads share the canonical <c>Result</c> envelope wire shape.
/// </summary>
internal sealed class ApiExceptionOperationTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        operation.Responses ??= [];
        operation.Responses.TryAdd("400", new OpenApiResponse { Description = "Bad Request" });
        operation.Responses.TryAdd("404", new OpenApiResponse { Description = "Not Found" });
        operation.Responses.TryAdd("500", new OpenApiResponse { Description = "Internal Server Error" });

        var requiresAuth = context.Description.ActionDescriptor.EndpointMetadata
            .Any(m => m is IAuthorizeData);

        if (requiresAuth)
        {
            operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Unauthorized" });
            operation.Responses.TryAdd("403", new OpenApiResponse { Description = "Forbidden" });
        }

        return Task.CompletedTask;
    }
}
