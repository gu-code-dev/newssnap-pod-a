using Microsoft.EntityFrameworkCore;

using NewsSnap.Infrastructure.Persistence;
using NewsSnap.Application.Retention;
using NewsSnap.Infrastructure.Retention;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

builder.Services.AddDbContext<NewsSnapDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IRetentionService, EfRetentionService>();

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
    var retention = scope.ServiceProvider.GetRequiredService<IRetentionService>();
    var days = app.Configuration.GetValue<int?>("RETENTION_DAYS") ?? 30;
    var result = await retention.RunAsync(new RunRetentionRequest(days, 1000));
    Console.WriteLine($"Retention: cleared {result.ExtractsCleared} extracts in {result.Batches} batches (cutoff {result.Cutoff:u}).");
    return;
}
if (app.Environment.IsDevelopment())
{
    // OpenAPI document: /openapi/v1.json. Swagger UI: /swagger
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "v1"));
}

app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");
app.MapControllers();

app.Run();

// Exposed so integration tests can use WebApplicationFactory<Program>.
public partial class Program;
