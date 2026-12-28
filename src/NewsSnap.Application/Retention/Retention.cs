namespace NewsSnap.Application.Retention;

public sealed record RunRetentionRequest(int RetentionDays = 30, int BatchSize = 1000)
{
    public void Validate()
    {
        if (RetentionDays < 0)
            throw new ArgumentOutOfRangeException(nameof(RetentionDays), "Retention days cannot be negative.");
        if (BatchSize is < 1 or > 5000)
            throw new ArgumentOutOfRangeException(nameof(BatchSize), "Batch size must be between 1 and 5000.");
    }
}

public sealed record RunRetentionResult(int ExtractsCleared, int Batches, DateTimeOffset Cutoff);

public interface IRetentionService
{
    Task<RunRetentionResult> RunAsync(RunRetentionRequest request, CancellationToken cancellationToken = default);
}
