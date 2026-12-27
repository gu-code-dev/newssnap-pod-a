using FluentValidation;

using Microsoft.EntityFrameworkCore;

using NewsSnap.Application.Interactions;

using NewsSnap.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddScoped<IInteractionStore, InteractionStore>();
builder.Services.AddScoped<IInteractionService, InteractionService>();
builder.Services.AddScoped<IValidator<CreateCommentRequest>, CreateCommentValidator>();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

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