using DemoUi.Dto;

namespace DemoUi.Logic;

public class TrafficGeneratorService(
  TrackClinicApiClient client,
  Serilog.ILogger logger,
  TrafficMetrics trafficMetrics,
  TrafficLogs trafficLogs,
  ContinuousTrafficTask continuousTrafficTask)
  : IAsyncDisposable
{
  // RPS calculation
  private readonly IContinuousTrafficTask _continuousTask = continuousTrafficTask;
  private ITrafficStatsTask? _statsTask;

  public IReadOnlyList<TrafficLogItem> RecentLogs => trafficLogs.GetLogItems();

  public TrafficStats GetStats() =>
    trafficMetrics.CreateTrafficStats(
      _continuousTask.IsRunning,
      _continuousTask.GetActiveConcurrency());

  public async Task<ScenarioExecutionResultDto> RunSingleScenario(SeededScenarioPreset seededScenarioPreset,
    IStateChangeObserver observer, CancellationToken cancellationToken)
  {
    var result = await client.ExecuteScenarioAsync(
      seededScenarioPreset.Artist,
      seededScenarioPreset.Song1,
      seededScenarioPreset.Song2,
      cancellationToken);
    trafficMetrics.RecordScenarioResult(trafficLogs, result);
    await observer.Refresh();
    return result;
  }

  public async Task RunBatch(int scenarioCount, int concurrency, int delayMs, IStateChangeObserver observer,
    CancellationToken cancellationToken)
  {
    await Parallel.ForAsync(
      0,
      scenarioCount,
      new ParallelOptions
      {
        MaxDegreeOfParallelism = concurrency,
        CancellationToken = cancellationToken
      },
      async (_, ct) =>
      {
        try
        {
          var preset = SeededScenarioPreset.CreateRandomInstanceWithConsistentId();
          var result = await client.ExecuteScenarioAsync(
            preset.Artist,
            preset.Song1,
            preset.Song2,
            ct);
          trafficMetrics.RecordScenarioResult(trafficLogs, result);

          await Task.Delay(delayMs, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
          logger.Error(ex, "Error in batch scenario worker");
        }
      });
    await observer.Refresh();
  }

  public async Task StartContinuous(int concurrency, int delayBetweenScenariosMs, IStateChangeObserver observer)
  {
    await _continuousTask.StartAsync(concurrency, delayBetweenScenariosMs, observer);
  }

  public async Task StopContinuous(IStateChangeObserver observer)
  {
    await _continuousTask.StopAsync(observer);
  }

  public async Task ResetStats(IStateChangeObserver observer)
  {
    trafficMetrics.Reset();
    trafficLogs.Reset();
    await observer.Refresh();
  }

  public async ValueTask DisposeAsync()
  {
    await (_statsTask?.FinishAsync() ?? Task.CompletedTask);
    await _continuousTask.FinishAsync();
  }

  public void Initialize(IStateChangeObserver stateChangeObserver)
  {
    _statsTask = new TrafficStatsTask(
      logger,
      stateChangeObserver,
      trafficMetrics.CleanOldTimestamps);

  }
}
