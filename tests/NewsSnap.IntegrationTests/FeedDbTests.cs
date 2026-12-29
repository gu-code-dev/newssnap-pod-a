using System.Net.Http.Json;

using NewsSnap.Application.Feed;

namespace NewsSnap.IntegrationTests;

public class FeedDbTests(FeedDbFixture db) : IClassFixture<FeedDbFixture>
{
    [Fact]
    public async Task Feed_NewStoriesBetweenPages_NoDuplicatesAndNoGaps()
    {
        var category = await db.AddCategoryAsync("tech");
        var original = new List<Guid>();
        for (var i = 0; i < 5; i++)
        {
            original.Add(await db.AddStoryAsync(category, $"Story {i}"));
        }

        var page = await GetPageAsync("/api/v1/feed?category=tech&pageSize=2");
        var seen = page.Items.Select(x => x.Id).ToList();
        await db.AddStoryAsync(category, "Arrived later");

        while (page.NextCursor is not null)
        {
            page = await GetPageAsync($"/api/v1/feed?category=tech&pageSize=2&cursor={page.NextCursor}");
            seen.AddRange(page.Items.Select(x => x.Id));
        }

        original.Reverse();
        Assert.Equal(original, seen);
    }

    [Fact]
    public async Task Search_HeadlineMatch_RanksFirst()
    {
        var category = await db.AddCategoryAsync("weather");
        var headline = await db.AddStoryAsync(category, "Monsoon reaches Kerala");
        var body = await db.AddStoryAsync(category, "Farmers plan sowing", "The monsoon is expected soon.");
        List<Guid> found = [];

        // The full-text index fills in the background.
        for (var attempt = 0; attempt < 60 && found.Count < 2; attempt++)
        {
            await Task.Delay(TimeSpan.FromSeconds(1));
            var items = await db.Client.GetFromJsonAsync<List<StorySummaryDto>>("/api/v1/search?q=monsoon");
            found = items!.Select(x => x.Id).ToList();
        }

        Assert.Equal(new List<Guid> { headline, body }, found);
    }

    [Fact]
    public async Task GetById_ReadyStory_ReturnsSources()
    {
        var category = await db.AddCategoryAsync("campus");
        var id = await db.AddStoryAsync(category, "Placement drive opens");

        var story = await db.Client.GetFromJsonAsync<StoryDetailDto>($"/api/v1/stories/{id}");

        Assert.Single(story!.Sources);
    }

    private async Task<FeedPageDto> GetPageAsync(string url) =>
        (await db.Client.GetFromJsonAsync<FeedPageDto>(url))!;
}