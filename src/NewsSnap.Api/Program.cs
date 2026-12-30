using FluentValidation;

using Microsoft.EntityFrameworkCore;

using NewsSnap.Api.Middleware;
using NewsSnap.Application.Feed;
using NewsSnap.Application.Retention;
using NewsSnap.Infrastructure.Persistence;

using Serilog;
using Serilog.Formatting.Compact;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.With<MaskingEnricher>();

    if (builder.Environment.IsDevelopment())
    {
        loggerConfiguration.WriteTo.Console(
            outputTemplate:
                "[{Timestamp:HH:mm:ss} {Level:u3}] {CorrelationId} {UserId} {Message:lj}{NewLine}{Exception}");
    }
    else
    {
        loggerConfiguration.WriteTo.Console(new CompactJsonFormatter());
    }
});

builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddScoped<IStoryReadStore, StoryReadStore>();
builder.Services.AddScoped<IFeedService, FeedService>();
builder.Services.AddSingleton<IValidator<FeedRequest>, FeedRequestValidator>();
builder.Services.AddSingleton<IValidator<SearchRequest>, SearchRequestValidator>();
builder.Services.AddScoped<IRetentionService, RetentionService>();

builder.Services.AddDbContext<NewsSnapDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

if (args.Contains("--seed"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<NewsSnapDbContext>();
    var path = Path.Combine(app.Environment.ContentRootPath, "..", "..", "config", "sources.json");
    await SourceSeeder.SeedAsync(db, path);
    return;
}

if (args.Contains("--retention"))
{
    using var scope = app.Services.CreateScope();
    var service = scope.ServiceProvider.GetRequiredService<IRetentionService>();
    var days = app.Configuration.GetValue("RETENTION_DAYS", 30);
    var count = await service.ClearOldExtractsAsync(days);
    Console.WriteLine($"Cleared {count} extracts.");
    return;
}

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseSerilogRequestLogging();

// Unhandled errors and empty 4xx responses both come back as ProblemDetails.
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    // OpenAPI document: /openapi/v1.json. Swagger UI: /swagger
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "v1"));
}

app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");
app.MapControllers();
app.MapRazorPages();

app.Run();

// Exposed so integration tests can use WebApplicationFactory<Program>.
public partial class Program;