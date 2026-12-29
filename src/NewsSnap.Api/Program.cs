using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

using NewsSnap.Api.Auth;
using NewsSnap.Application.Feed;
using NewsSnap.Infrastructure.Identity;
using NewsSnap.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// OpenAPI configuration with JWT Bearer authentication.
builder.Services.AddOpenApi(options =>
{
    // Register JWT Bearer security scheme.
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();

        document.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] =
            new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Enter your JWT access token."
            };

        return Task.CompletedTask;
    });

    // Apply authentication requirements only to protected endpoints.
    options.AddOperationTransformer((operation, context, cancellationToken) =>
    {
        var requiresAuthorization = context.Description
            .ActionDescriptor
            .EndpointMetadata
            .OfType<IAuthorizeData>()
            .Any();

        if (requiresAuthorization)
        {
            operation.Security ??= [];

            operation.Security.Add(
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(
                        "Bearer",
                        context.Document)] = []
                });
        }

        return Task.CompletedTask;
    });
});

builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();

builder.Services.AddScoped<IStoryReadStore, StoryReadStore>();
builder.Services.AddScoped<IFeedService, FeedService>();

builder.Services.AddSingleton<IValidator<FeedRequest>, FeedRequestValidator>();
builder.Services.AddSingleton<IValidator<SearchRequest>, SearchRequestValidator>();

// JWT Authentication
builder.Services.AddNewsSnapAuth();

builder.Services.AddSingleton<IValidator<RegisterRequest>, RegisterRequestValidator>();
builder.Services.AddSingleton<IValidator<LoginRequest>, LoginRequestValidator>();
builder.Services.AddSingleton<IValidator<RefreshRequest>, RefreshRequestValidator>();

// Database configuration
builder.Services.AddDbContext<NewsSnapDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// Database seeding
if (args.Contains("--seed"))
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<NewsSnapDbContext>();

    var path = Path.Combine(
        app.Environment.ContentRootPath,
        "..",
        "..",
        "config",
        "sources.json");

    await SourceSeeder.SeedAsync(db, path);

    var demoPassword = app.Configuration["DEMO_PASSWORD"];

    if (!string.IsNullOrWhiteSpace(demoPassword))
    {
        var auth = scope.ServiceProvider
            .GetRequiredService<AuthService>();

        await DemoUserSeeder.SeedAsync(auth, demoPassword);
    }

    return;
}

// Exception handling
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    // OpenAPI document and Swagger UI
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "v1");
    });
}

// Authentication and authorization middleware
app.UseAuthentication();
app.UseAuthorization();

// Application endpoints
app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");

app.MapControllers();

app.Run();

// Exposed for integration tests using WebApplicationFactory.
public partial class Program;