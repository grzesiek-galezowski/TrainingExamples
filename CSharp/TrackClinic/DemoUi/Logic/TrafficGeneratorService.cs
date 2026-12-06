using DemoUi.Dto;

namespace DemoUi.Logic;

public class TrafficGeneratorService(
  TrackClinicApiClient client,
  ILogger<TrafficGeneratorService> logger,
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
    var semaphore = new SemaphoreSlim(concurrency, concurrency);
    var tasks = new List<Task>();

    for (var i = 0; i < scenarioCount; i++)
    {
      await semaphore.WaitAsync(cancellationToken);
      tasks.Add(Task.Run(async () =>
      {
        try
        {
          var preset = SeededScenarioPreset.CreateRandomInstanceWithConsistentId();
          var result = await client.ExecuteScenarioAsync(preset.Artist, preset.Song1, preset.Song2, cancellationToken);
          trafficMetrics.RecordScenarioResult(trafficLogs, result);

          await Task.Delay(delayMs, cancellationToken);
        }
        catch (Exception ex)
        {
          logger.LogError(ex, "Error in batch scenario worker");
        }
        finally
        {
          semaphore.Release();
        }
      },
      cancellationToken));
    }

    await Task.WhenAll(tasks);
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

  public void ResetStats(IStateChangeObserver observer)
  {
    trafficMetrics.Reset();
    trafficLogs.Reset();
    observer.Refresh();
  }

  public async ValueTask DisposeAsync()
  {
    await (_statsTask?.FinishAsync() ?? Task.CompletedTask);
    await _continuousTask.FinishAsync();
  }

  public void Initialize(IStateChangeObserver stateChangeObserver)
  {
    _statsTask = new TrafficStatsTask( //bug extract (maybe factory or sth? Or similar to continuous task?)
      logger,
      stateChangeObserver,
      trafficMetrics.CleanOldTimestamps);

  }
}
