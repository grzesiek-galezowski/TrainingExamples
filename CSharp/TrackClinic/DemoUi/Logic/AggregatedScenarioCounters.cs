namespace DemoUi.Logic;

public class AggregatedScenarioCounters
{
  private readonly Lock _gate = new();
  private long _totalScenarios;
  private long _successfulScenarios;
  private long _failedScenarios;
  private long _totalRequests;
  private long _successfulRequests;
  private long _failedRequests;
  private long _totalLatencyMs;

  public void RecordScenario(bool success)
  {
    lock (_gate)
    {
      _totalScenarios++;
      if (success)
      {
        _successfulScenarios++;
      }
      else
      {
        _failedScenarios++;
      }
    }
  }

  public void RecordRequest(bool success, long elapsedMilliseconds)
  {
    lock (_gate)
    {
      _totalRequests++;
      if (success)
      {
        _successfulRequests++;
      }
      else
      {
        _failedRequests++;
      }

      _totalLatencyMs += elapsedMilliseconds;
    }
  }

  public void Reset()
  {
    lock (_gate)
    {
      _totalScenarios = 0;
      _successfulScenarios = 0;
      _failedScenarios = 0;
      _totalRequests = 0;
      _successfulRequests = 0;
      _failedRequests = 0;
      _totalLatencyMs = 0;
    }
  }

  public (long TotalScenarios, long SuccessfulScenarios, long FailedScenarios, long TotalRequests,
    long SuccessfulRequests, long FailedRequests, long TotalLatencyMs) ReadSnapshot()
  {
    lock (_gate)
    {
      return (_totalScenarios, _successfulScenarios, _failedScenarios, _totalRequests,
        _successfulRequests, _failedRequests, _totalLatencyMs);
    }
  }
}
