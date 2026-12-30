using NewsSnap.Application.Interactions;
using NewsSnap.Domain.Entities;
using NewsSnap.Domain.Enums;

namespace NewsSnap.UnitTests;

public sealed class InteractionServiceTests
{
    private readonly FakeStore _store = new();
    private readonly Guid _readerId = Guid.NewGuid();
    private readonly Guid _storyId = Guid.NewGuid();

    private InteractionService Service()
    {
        _store.Readers.Add(_readerId);
        _store.Stories.Add(_storyId);
        return new InteractionService(_store);
    }

    [Fact]
    public async Task Like_Twice_RecordsOneInteraction()
    {
        var service = Service();

        var first = await service.SetLikeAsync(_readerId, _storyId, true, default);
        var second = await service.SetLikeAsync(_readerId, _storyId, true, default);

        Assert.Equal(InteractionOutcome.Done, first);
        Assert.Equal(InteractionOutcome.Done, second);
        Assert.Single(_store.Interactions);
    }

    [Fact]
    public async Task Unlike_WhenNeverLiked_StillSucceeds()
    {
        var service = Service();

        var outcome = await service.SetLikeAsync(_readerId, _storyId, false, default);

        Assert.Equal(InteractionOutcome.Done, outcome);
        Assert.Empty(_store.Interactions);
    }

    [Fact]
    public async Task Bookmark_RecordsSaveInteraction()
    {
        var service = Service();

        await service.SetBookmarkAsync(_readerId, _storyId, true, default);

        Assert.Contains(
            (_readerId, _storyId, InteractionType.Save), _store.Interactions);
    }

    [Fact]
    public async Task Like_UnknownStory_ReturnsStoryNotFound()
    {
        var service = Service();

        var outcome = await service.SetLikeAsync(
            _readerId, Guid.NewGuid(), true, default);

        Assert.Equal(InteractionOutcome.StoryNotFound, outcome);
    }

    [Fact]
    public async Task Like_UnknownReader_ReturnsReaderNotFound()
    {
        var service = Service();

        var outcome = await service.SetLikeAsync(
            Guid.NewGuid(), _storyId, true, default);

        Assert.Equal(InteractionOutcome.ReaderNotFound, outcome);
    }

    [Fact]
    public async Task Comments_PageWithCursor_NoDuplicatesNoGaps()
    {
        var service = Service();
        for (var i = 0; i < 5; i++)
        {
            await service.AddCommentAsync(
                _readerId, _storyId, new CreateCommentRequest($"c{i}"), default);
        }

        var seen = new List<string>();
        string? cursor = null;
        do
        {
            var (outcome, page) = await service.ListCommentsAsync(
                _storyId, cursor, 2, default);
            Assert.Equal(InteractionOutcome.Done, outcome);
            seen.AddRange(page!.Items.Select(c => c.Text));
            cursor = page.NextCursor;
        }
        while (cursor is not null);

        Assert.Equal(["c0", "c1", "c2", "c3", "c4"], seen);
    }

    [Fact]
    public async Task RemovedComment_DisappearsFromList()
    {
        var service = Service();
        var (_, comment) = await service.AddCommentAsync(
            _readerId, _storyId, new CreateCommentRequest("spam"), default);

        var removed = await service.RemoveCommentAsync(comment!.Id, default);
        var removedAgain = await service.RemoveCommentAsync(comment.Id, default);
        var (_, page) = await service.ListCommentsAsync(_storyId, null, 20, default);

        Assert.Equal(InteractionOutcome.Done, removed);
        Assert.Equal(InteractionOutcome.Done, removedAgain);
        Assert.Empty(page!.Items);
    }

    [Fact]
    public async Task ListComments_BadCursor_ReturnsInvalidCursor()
    {
        var service = Service();

        var (outcome, _) = await service.ListCommentsAsync(
            _storyId, "not-a-cursor!!", 20, default);

        Assert.Equal(InteractionOutcome.InvalidCursor, outcome);
    }

    [Fact]
    public async Task Validator_RejectsEmptyAndLongText()
    {
        var validator = new CreateCommentValidator();

        Assert.False((await validator.ValidateAsync(
            new CreateCommentRequest("  "))).IsValid);
        Assert.False((await validator.ValidateAsync(
            new CreateCommentRequest(new string('a', 1001)))).IsValid);
        Assert.True((await validator.ValidateAsync(
            new CreateCommentRequest("good summary"))).IsValid);
    }

    private sealed class FakeStore : IInteractionStore
    {
        public HashSet<Guid> Readers { get; } = [];
        public HashSet<Guid> Stories { get; } = [];
        public HashSet<(Guid, Guid, InteractionType)> Interactions { get; } = [];
        public List<Comment> Comments { get; } = [];

        public Task<bool> StoryExistsAsync(Guid storyId, CancellationToken ct) =>
            Task.FromResult(Stories.Contains(storyId));

        public Task<bool> ReaderExistsAsync(Guid readerId, CancellationToken ct) =>
            Task.FromResult(Readers.Contains(readerId));

        public Task AddInteractionAsync(
            Guid readerId, Guid storyId, InteractionType type, CancellationToken ct)
        {
            Interactions.Add((readerId, storyId, type));
            return Task.CompletedTask;
        }

        public Task RemoveInteractionAsync(
            Guid readerId, Guid storyId, InteractionType type, CancellationToken ct)
        {
            Interactions.Remove((readerId, storyId, type));
            return Task.CompletedTask;
        }

        public Task AddCommentAsync(Comment comment, CancellationToken ct)
        {
            Comments.Add(comment);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Comment>> ListCommentsAsync(
            Guid storyId,
            DateTimeOffset? afterCreatedAt,
            Guid? afterId,
            int take,
            CancellationToken ct)
        {
            var rows = Comments
                .Where(c => c.StoryId == storyId && c.RemovedAt is null)
                .Where(c => afterCreatedAt is null ||
                    c.CreatedAt > afterCreatedAt ||
                    (c.CreatedAt == afterCreatedAt && c.Id.CompareTo(afterId!.Value) > 0))
                .OrderBy(c => c.CreatedAt).ThenBy(c => c.Id)
                .Take(take)
                .ToList();
            return Task.FromResult<IReadOnlyList<Comment>>(rows);
        }

        public Task<Comment?> FindCommentAsync(Guid commentId, CancellationToken ct) =>
            Task.FromResult(Comments.FirstOrDefault(c => c.Id == commentId));

        public Task SaveChangesAsync(CancellationToken ct) => Task.CompletedTask;
    }
}