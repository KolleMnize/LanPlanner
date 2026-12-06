using LanPlanner.Api.Authentication;
using LanPlanner.Application.Interfaces;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddProblemDetails();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HttpContextCurrentUser>();
builder.Services.AddAccessJwtAuthentication(builder.Configuration);

LanPlanner.Application.Installer.DependencyInjection.RegisterApplicationServices(builder.Services, builder.Environment);

var connectionString = builder.Configuration.GetConnectionString("LanPlanner")
    ?? throw new InvalidOperationException("ConnectionStrings:LanPlanner ist nicht konfiguriert (User Secrets).");

LanPlanner.Infrastructure.Installer.DependencyInjection.RegisterInfrastructureServices(builder.Services, connectionString);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("AccessJwt", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Name = AuthenticationExtensions.AccessJwtHeader,
        Description = "JWT, wie es Cloudflare Access im Header mitschickt (lokal: Test-Token)."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("AccessJwt", document)] = []
    });
});


var app = builder.Build();
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
    //(c =>
    //{
    //    c.SwaggerEndpoint("/openapi/v1.json", "OpenAPI V1");
    //});
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();