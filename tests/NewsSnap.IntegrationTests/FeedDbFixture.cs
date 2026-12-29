using DotNet.Testcontainers.Builders;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using NewsSnap.Domain.Entities;
using NewsSnap.Infrastructure.Persistence;

using Testcontainers.MsSql;

namespace NewsSnap.IntegrationTests;

public sealed class FeedDbFixture : IAsyncLifetime
{
    private MsSqlContainer? _container;
    private WebApplicationFactory<Program>? _factory;

    public HttpClient Client { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        // The repo's image adds full-text search to SQL Server.
        var image = new ImageFromDockerfileBuilder()
            .WithDockerfileDirectory(CommonDirectoryPath.GetSolutionDirectory(), "deploy/sqlserver")
            .WithDockerfile("Dockerfile")
            .Build();
        await image.CreateAsync();

        _container = new MsSqlBuilder(image).Build();
        await _container.StartAsync();

        var connection = new SqlConnectionStringBuilder(_container.GetConnectionString())
        {
            InitialCatalog = "NewsSnapTests"
        };
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(
            b => b.UseSetting("ConnectionStrings:Default", connection.ConnectionString));
        Client = _factory.CreateClient();

        using var scope = _factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<NewsSnapDbContext>().Database.MigrateAsync();
    }

    public async Task<Guid> AddCategoryAsync(string name)
    {
        using var scope = _factory!.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NewsSnapDbContext>();
        var category = Category.Create(name);
        db.Add(category);
        await db.SaveChangesAsync();
        return category.Id;
    }

    public async Task<Guid> AddStoryAsync(Guid categoryId, string title, string extract = "")
    {
        using var scope = _factory!.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NewsSnapDbContext>();
        var key = Guid.NewGuid().ToString("N");
        var source = Source.Create("Source", $"https://example.com/{key}/rss");
        var story = Story.Create(Article.Create(
            source, title, $"https://example.com/{key}", DateTimeOffset.UtcNow, extract));
        story.MarkAsReady();
        story.AssignCategory(categoryId);
        db.Add(story);
        await db.SaveChangesAsync();
        return story.Id;
    }

    public async Task DisposeAsync()
    {
        _factory?.Dispose();
        if (_container is not null)
        {
            await _container.DisposeAsync();
        }
    }
}