using System.Diagnostics;

namespace TrackClinic.EndpointHandlers;

public class MeasuringEndpoint(
  HttpContext httpContext,
  IServiceEndpoint innerEndpoint,
  TrackClinicMetrics metrics,
  string operation) : IServiceEndpoint
{
  public async Task Handle(CancellationToken cancellationToken)
  {
    var stopwatch = Stopwatch.StartNew();
    try
    {
      await innerEndpoint.Handle(cancellationToken);
    }
    finally
    {
      metrics.RecordSongOperation(stopwatch.Elapsed, operation);
      stopwatch.Stop();
    }
  }
}