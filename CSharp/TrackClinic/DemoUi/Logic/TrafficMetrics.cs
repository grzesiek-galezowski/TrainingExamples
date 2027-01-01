using System.Collections.Concurrent;
using System.Diagnostics;
using DemoUi.Dto;

namespace DemoUi.Logic;

public class TrafficMetrics
{
  private readonly AggregatedScenarioCounters _aggregatedScenarioCounters = new();
  private readonly ConcurrentQueue<long> _requestTimestamps = new();

  public void CleanOldTimestamps()
  {
    var cutoff = CalculateTimestampsCutoff();
    while (ThereIsAnyTimestampBefore(cutoff))
    {
      _requestTimestamps.TryDequeue(out _);
    }
  }

  private bool ThereIsAnyTimestampBefore(long cutoff)
  {
    return _requestTimestamps.TryPeek(out var timestamp) && timestamp < cutoff;
  }

  public void Reset()
  {
    _aggregatedScenarioCounters.Reset();

    while (_requestTimestamps.TryDequeue(out _)) { }
  }

  public void RecordScenarioResult(TrafficLogs trafficLogs, ScenarioExecutionResultDto result)
  {
    _aggregatedScenarioCounters.RecordScenario(result.Success);

    var now = Stopwatch.GetTimestamp();

    foreach (var step in result.Steps)
    {
      _aggregatedScenarioCounters.RecordRequest(step.IsSuccess, step.ElapsedMilliseconds);
      _requestTimestamps.Enqueue(now);

      trafficLogs.Add(TrafficLogItem.From(result, step));
    }
  }

  public TrafficStats CreateTrafficStats(bool continuousTaskIsRunning, int activeConcurrency)
  {
    var counters = _aggregatedScenarioCounters.ReadSnapshot();
    var avgLatency = counters.TotalRequests > 0
      ? (double)counters.TotalLatencyMs / counters.TotalRequests
      : 0.0;

    return new TrafficStats
    {
      TotalScenarios = counters.TotalScenarios,
      SuccessfulScenarios = counters.SuccessfulScenarios,
      FailedScenarios = counters.FailedScenarios,
      TotalRequests = counters.TotalRequests,
      SuccessfulRequests = counters.SuccessfulRequests,
      FailedRequests = counters.FailedRequests,
      CurrentRps = CalculateCurrentRps(),
      AverageLatencyMs = Math.Round(avgLatency, 1),
      IsContinuousRunning = continuousTaskIsRunning,
      ActiveConcurrency = activeConcurrency
    };
  }

  private int CalculateCurrentRps()
  {
    var cutoff = CalculateTimestampsCutoff();
    return _requestTimestamps.Count(timestamp => timestamp >= cutoff);
  }

  private static long CalculateTimestampsCutoff()
  {
    return Stopwatch.GetTimestamp() - Stopwatch.Frequency;
  }
}