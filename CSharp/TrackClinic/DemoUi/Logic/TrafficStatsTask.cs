namespace DemoUi.Logic;

internal interface ITrafficStatsTask
{
  Task FinishAsync();
}

internal sealed class TrafficStatsTask : ITrafficStatsTask
{
  private readonly CancellationTokenSource _cancellationTokenSource = new();
  private readonly Task _task;

  public TrafficStatsTask(
    ILogger<TrafficGeneratorService> logger,
    Func<IStateChangeObserver> getStateChangeObserver,
    Action cleanOldTimestamps)
  {
    _task = Task.Run(async () =>
    {
      using var periodicTimer = new PeriodicTimer(TimeSpan.FromSeconds(1));
      try
      {
        while (await periodicTimer.WaitForNextTickAsync(_cancellationTokenSource.Token))
        {
          try
          {
            cleanOldTimestamps();
            await getStateChangeObserver().Refresh();
          }
          catch (OperationCanceledException)
          {
          }
          catch (Exception ex)
          {
            logger.LogError(ex, "Error in stats refresh timer");
          }
        }
      }
      catch (OperationCanceledException)
      {
      }
    });
  }

  public async Task FinishAsync()
  {
    await _cancellationTokenSource.CancelAsync();
    await _task;
    _cancellationTokenSource.Dispose();
  }
}
