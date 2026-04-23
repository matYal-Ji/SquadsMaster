namespace SquadsMaster.Services;

public class StaleResponseCleanupService(
    ResponseStore store,
    ILogger<StaleResponseCleanupService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromDays(7);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Stale response cleanup started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                store.EvictStale();
                logger.LogInformation("Eviction ran at {Time}", DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Eviction error.");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }
}