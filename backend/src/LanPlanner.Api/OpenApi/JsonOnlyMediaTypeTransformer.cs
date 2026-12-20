using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace LanPlanner.Api.OpenApi;

/// <summary>
/// Keeps only <c>application/json</c> as media type of request bodies and responses in the OpenAPI document.
/// </summary>
/// <remarks>
/// MVC also lists <c>text/json</c> and <c>application/*+json</c> for request bodies, and <c>text/plain</c>
/// and <c>text/json</c> for responses. The frontend client generator would then send the wildcard type
/// <c>application/*+json</c> as <c>Content-Type</c> and pick the wrong response type.
/// The API itself still accepts and produces all of them; only the schema is narrowed.
/// This replaces a controller-level <c>[Produces("application/json")]</c>, which would also turn
/// <c>application/problem+json</c> error responses into <c>application/json</c> at runtime.
/// </remarks>
internal sealed class JsonOnlyMediaTypeTransformer : IOpenApiOperationTransformer
{
    private const string JsonMediaType = "application/json";

    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        KeepJsonOnly(operation.RequestBody?.Content);

        if (operation.Responses is not null)
        {
            foreach (var response in operation.Responses.Values)
                KeepJsonOnly(response.Content);
        }

        return Task.CompletedTask;
    }

    private static void KeepJsonOnly(IDictionary<string, OpenApiMediaType>? content)
    {
        if (content is null || !content.ContainsKey(JsonMediaType))
            return;

        foreach (var mediaType in content.Keys.Where(key => key != JsonMediaType).ToList())
            content.Remove(mediaType);
    }
}
