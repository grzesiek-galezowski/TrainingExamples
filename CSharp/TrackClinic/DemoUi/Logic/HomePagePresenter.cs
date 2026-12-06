using System.Globalization;
using DemoUi.Components.Pages;
using DemoUi.Dto;

namespace DemoUi.Logic;

public class HomePagePresenter(TrafficGeneratorService trafficService) : IDisposable
{
  private readonly CancellationTokenSource _cts = new();

  public int Concurrency { get; set; } = 5;
  public int DelayMs { get; set; } = 100;
  public int BatchCount { get; set; } = 25;

  public bool IsSingleRunning { get; private set; }
  public bool IsBatchRunning { get; private set; }
  public ScenarioExecutionResultDto? LastSingleResult { get; private set; }
  public SeededScenarioPresetDto Preset { get; private set; } = new("Pink Floyd", "Comfortably Numb", "Echoes");

  public TrafficStats Stats => trafficService.GetStats(); //bug this is used like a property but has a side effect inside
  public IReadOnlyList<TrafficLogItem> RecentLogs => trafficService.RecentLogs;

  public void Initialize(IStateChangeObserver stateChangeObserver)
  {
    trafficService.Initialize(stateChangeObserver);
    PickRandomPreset();
  }

  public void PickRandomPreset()
  {
    Preset = new SeededScenarioPresetDto(SeededScenarioPreset.CreateRandomInstanceWithConsistentId());
  }

  public async Task RunSingle(IStateChangeObserver observer)
  {
    if (IsSingleRunning) return;
    IsSingleRunning = true;
    try
    {
      LastSingleResult = await trafficService.RunSingleScenario(Preset.ToSeededScenarioPreset(), observer, _cts.Token);
    }
    catch (Exception ex)
    {
      LastSingleResult = ScenarioExecutionResultDto.Error(Preset.ToSeededScenarioPreset(), ex);
    }
    finally
    {
      IsSingleRunning = false;
    }
  }

  public async Task RunBatch(IStateChangeObserver observer)
  {
    if (IsBatchRunning) return;
    IsBatchRunning = true;
    try
    {
      await trafficService.RunBatch(BatchCount, Concurrency, DelayMs, observer, _cts.Token);
    }
    finally
    {
      IsBatchRunning = false;
    }
  }

  public async Task StartContinuous(IStateChangeObserver observer) //bug
  {
    await trafficService.StartContinuous(Concurrency, DelayMs, observer);
  }

  public async Task StopContinuous(IStateChangeObserver observer)
  {
    await trafficService.StopContinuous(observer);
  }

  public void ResetStats(IStateChangeObserver observer)
  {
    LastSingleResult = null;
    trafficService.ResetStats(observer);
  }

  public string GetSuccessRate()
  {
    if (Stats.TotalRequests == 0) return "100";
    var rate = (double)Stats.SuccessfulRequests / Stats.TotalRequests * 100.0;
    return rate.ToString("F1", CultureInfo.InvariantCulture);
  }

  public void Dispose()
  {
    _cts.Cancel();
    _cts.Dispose();
  }
}