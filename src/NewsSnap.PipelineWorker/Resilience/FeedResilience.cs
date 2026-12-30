using System.Collections.Concurrent;

using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;

namespace NewsSnap.PipelineWorker.Resilience;

public sealed class FeedResilience(TimeSpan? retryDelay = null)
{
    private readonly ConcurrentDictionary<string, ResiliencePipeline> _pipelines = new();

    public ResiliencePipeline For(string feedUrl) => _pipelines.GetOrAdd(feedUrl, _ => Build());

    private ResiliencePipeline Build()
    {
        var failures = new PredicateBuilder()
            .Handle<HttpRequestException>()
            .Handle<TaskCanceledException>();

        return new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                ShouldHandle = failures,
                MaxRetryAttempts = 4,
                Delay = retryDelay ?? TimeSpan.FromSeconds(1),
                BackoffType = DelayBackoffType.Exponential
            })
            .AddCircuitBreaker(new CircuitBreakerStrategyOptions
            {
                ShouldHandle = failures,
                FailureRatio = 1.0,
                MinimumThroughput = 5,
                SamplingDuration = TimeSpan.FromMinutes(10),
                BreakDuration = TimeSpan.FromMinutes(5)
            })
            .Build();
    }
}