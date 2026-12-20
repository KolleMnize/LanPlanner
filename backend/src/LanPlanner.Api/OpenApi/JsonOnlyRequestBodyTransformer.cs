using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace LanPlanner.Api.OpenApi;

/// <summary>
/// Keeps only <c>application/json</c> as request body media type in the OpenAPI document.
/// </summary>
/// <remarks>
/// MVC also lists <c>text/json</c> and <c>application/*+json</c>. The frontend client generator
/// would then send the wildcard type <c>application/*+json</c> as <c>Content-Type</c>.
/// The API itself still accepts all three; only the schema is narrowed.
/// </remarks>
internal sealed class JsonOnlyRequestBodyTransformer : IOpenApiOperationTransformer
{
    private const string JsonMediaType = "application/json";

    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        var content = operation.RequestBody?.Content;
        if (content is null || !content.ContainsKey(JsonMediaType))
            return Task.CompletedTask;

        foreach (var mediaType in content.Keys.Where(key => key != JsonMediaType).ToList())
            content.Remove(mediaType);

        return Task.CompletedTask;
    }
}
