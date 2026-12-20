using System.Reflection;
using System.Text.Json.Serialization;
using LanPlanner.Api.Authentication;
using LanPlanner.Api.LiveNotifications;
using LanPlanner.Api.OpenApi;
using LanPlanner.Application.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// During the build, Microsoft.Extensions.ApiDescription.Server starts the app via the tool
// "GetDocument.Insider" only to write openapi.json. There are no user secrets and no database then.
// Dummy values let the startup checks below pass; a normal start still fails on missing configuration.
var isGeneratingOpenApiDocument = Assembly.GetEntryAssembly()?.GetName().Name == "GetDocument.Insider";
if (isGeneratingOpenApiDocument)
{
    builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
    {
        ["ConnectionStrings:LanPlanner"] = "Host=localhost;Database=openapi-document",
        ["AccessJwt:Issuer"] = "openapi-document",
        ["AccessJwt:Audience"] = "openapi-document",
        ["AccessJwt:SigningKey"] = "openapi-document-openapi-document-dummy"
    });
}

// Add services to the container.
// Numbers only as JSON numbers: the web defaults also accept "5" for 5, which makes every number
// in openapi.json "integer or string" and the generated client type "number | string".
// AddJsonOptions applies to the controllers, ConfigureHttpJsonOptions to the OpenAPI schema; keep both in sync.
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict);
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

builder.Services.AddProblemDetails();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HttpContextCurrentUser>();
builder.Services.AddAccessJwtAuthentication(builder.Configuration);

builder.Services.AddSignalR();
builder.Services.AddScoped<ILiveNotifier, SignalRLiveNotifier>();

LanPlanner.Application.Installer.DependencyInjection.RegisterApplicationServices(builder.Services, builder.Environment);

var connectionString = builder.Configuration.GetConnectionString("LanPlanner")
    ?? throw new InvalidOperationException("ConnectionStrings:LanPlanner ist nicht konfiguriert (User Secrets).");

LanPlanner.Infrastructure.Installer.DependencyInjection.RegisterInfrastructureServices(builder.Services, connectionString);

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<AccessJwtSecuritySchemeTransformer>();
    options.AddOperationTransformer<JsonOnlyRequestBodyTransformer>();
});

var app = builder.Build();
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "LanPlanner API"));
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<LiveHub>("/api/hubs/live");

app.Run();