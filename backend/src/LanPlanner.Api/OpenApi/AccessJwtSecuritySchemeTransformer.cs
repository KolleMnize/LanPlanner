using LanPlanner.Api.Authentication;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace LanPlanner.Api.OpenApi;

/// <summary>
/// Adds the <c>AccessJwt</c> security scheme to the OpenAPI document and requires it for every operation.
/// </summary>
/// <remarks>
/// The token travels in the header <see cref="AuthenticationExtensions.AccessJwtHeader"/>, set by
/// Cloudflare Access in production and by the dev proxy locally. Swagger UI uses this scheme
/// for its "Authorize" button.
/// </remarks>
internal sealed class AccessJwtSecuritySchemeTransformer : IOpenApiDocumentTransformer
{
    public const string SchemeName = "AccessJwt";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[SchemeName] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            In = ParameterLocation.Header,
            Name = AuthenticationExtensions.AccessJwtHeader,
            Description = "JWT, wie es Cloudflare Access im Header mitschickt (lokal: Test-Token)."
        };

        var requirement = new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(SchemeName, document)] = []
        };

        foreach (var path in document.Paths.Values)
        {
            if (path.Operations is null)
                continue;

            foreach (var operation in path.Operations.Values)
            {
                operation.Security ??= [];
                operation.Security.Add(requirement);
            }
        }

        return Task.CompletedTask;
    }
}
