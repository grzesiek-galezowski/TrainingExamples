using ILogger = Serilog.ILogger;

namespace DemoUi.Logic;

internal sealed class TrafficStatsTask
{
  private readonly CancellationTokenSource _cancellationTokenSource = new();
  private readonly Task _task;

  public TrafficStatsTask(
    ILogger logger,
    IStateChangeObserver stateChangeObserver,
    Action cleanOldTimestamps)
  {
    _task = Task.Run(
      async () =>
      {
        using var periodicTimer = new PeriodicTimer(TimeSpan.FromSeconds(1));
        try
        {
          while (await periodicTimer.WaitForNextTickAsync(_cancellationTokenSource.Token))
          {
            try
            {
              cleanOldTimestamps();
              await stateChangeObserver.Refresh();
            }
            catch (OperationCanceledException)
            {
              // No action needed; this is expected when the task is canceled.
            }
            catch (Exception ex)
            {
              logger.Error(ex, "Error in stats refresh timer");
            }
          }
        }
        catch (OperationCanceledException)
        {
          // No action needed; this is expected when the task is canceled.
        }
      },
      _cancellationTokenSource.Token);
  }

  public async Task FinishAsync()
  {
    await _cancellationTokenSource.CancelAsync();
    await _task;
    _cancellationTokenSource.Dispose();
  }
}
