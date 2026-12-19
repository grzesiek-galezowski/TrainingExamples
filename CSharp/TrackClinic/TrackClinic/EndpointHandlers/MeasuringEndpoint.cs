using System.Diagnostics;

namespace TrackClinic.EndpointHandlers;

public class MeasuringEndpoint(IServiceEndpoint innerEndpoint, TrackClinicMetrics metrics, string operation) : IServiceEndpoint
{
  public async Task Handle(HttpContext httpContext, CancellationToken cancellationToken)
  {
    var stopwatch = Stopwatch.StartNew();
    try
    {
      await innerEndpoint.Handle(httpContext, cancellationToken);
    }
    finally
    {
      metrics.RecordSongOperation(stopwatch.Elapsed, operation);
      stopwatch.Stop();
    }
  }
}