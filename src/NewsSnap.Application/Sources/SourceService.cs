using NewsSnap.Domain.Entities;

namespace NewsSnap.Application.Sources;

public sealed record CreateSourceRequest(string Name, string FeedUrl);

public sealed record SourceDto(Guid Id, string Name, string FeedUrl, string Health);

public sealed record CreateSourceResult(SourceDto? Source, string? Error, bool IsDuplicate = false);

public interface ISourceStore
{
    Task<bool> ExistsAsync(string feedUrl, CancellationToken ct);

    Task AddAsync(Source source, CancellationToken ct);

    Task<Source?> FindAsync(Guid id, CancellationToken ct);

    Task SaveAsync(CancellationToken ct);
}

public interface ISourceService
{
    Task<CreateSourceResult> CreateAsync(CreateSourceRequest request, CancellationToken ct);
    Task<bool> PauseAsync(Guid id, CancellationToken ct);

    Task<bool> ResumeAsync(Guid id, CancellationToken ct);

    Task<bool> RemoveAsync(Guid id, CancellationToken ct);
}

public sealed class SourceService(ISourceStore store) : ISourceService
{
    public async Task<CreateSourceResult> CreateAsync(CreateSourceRequest request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        var url = request.FeedUrl.Trim();

        if (name.Length is 0 or > 200 || url.Length > 800)
        {
            return new(null, "Name or feed URL has an invalid length.");
        }

        if (!await FeedUrlGuard.IsSafeAsync(url, ct))
        {
            return new(null, "Feed URL must be a public HTTP or HTTPS address.");
        }

        if (await store.ExistsAsync(url, ct))
        {
            return new(null, "This feed URL already exists.", true);
        }

        var source = Source.Create(name, url);
        await store.AddAsync(source, ct);

        return new(new SourceDto(source.Id, source.Name, source.FeedUrl, source.Health.ToString()), null);
    }
    public Task<bool> PauseAsync(Guid id, CancellationToken ct) => ChangeAsync(id, s => s.Pause(), ct);

    public Task<bool> ResumeAsync(Guid id, CancellationToken ct) => ChangeAsync(id, s => s.Resume(), ct);

    public Task<bool> RemoveAsync(Guid id, CancellationToken ct) => ChangeAsync(id, s => s.Remove(), ct);

    private async Task<bool> ChangeAsync(Guid id, Action<Source> change, CancellationToken ct)
    {
        var source = await store.FindAsync(id, ct);
        if (source is null || source.IsRemoved)
        {
            return false;
        }

        change(source);
        await store.SaveAsync(ct);
        return true;
    }
}