namespace NewsSnap.Application.Retention;

public interface IRetentionService
{
    Task<int> ClearOldExtractsAsync(int retentionDays, CancellationToken ct = default);
}