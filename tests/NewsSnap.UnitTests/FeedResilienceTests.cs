using NewsSnap.PipelineWorker.Resilience;

using Polly.CircuitBreaker;

using Xunit;

namespace NewsSnap.UnitTests;

public sealed class FeedResilienceTests
{
    [Fact]
    public async Task FiveFailures_OpenOnlyThatFeedsCircuit()
    {
        var resilience = new FeedResilience(TimeSpan.Zero);
        var calls = 0;

        ValueTask Fail(CancellationToken ct)
        {
            calls++;
            throw new HttpRequestException("Feed down");
        }

        await Assert.ThrowsAsync<HttpRequestException>(
            () => resilience.For("dead").ExecuteAsync(Fail).AsTask());
        await Assert.ThrowsAsync<BrokenCircuitException>(
            () => resilience.For("dead").ExecuteAsync(Fail).AsTask());
        Assert.Equal(5, calls);

        await resilience.For("healthy").ExecuteAsync(_ => ValueTask.CompletedTask);
    }
}