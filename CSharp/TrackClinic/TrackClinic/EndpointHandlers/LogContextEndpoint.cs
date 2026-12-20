using System.Collections.Immutable;
using Serilog.Context;
using Serilog.Core;

namespace TrackClinic.EndpointHandlers;

public class LogContextEndpoint(
  HttpContext httpContext,
  IServiceEndpoint createSongProjectEndpoint,
  ImmutableArray<ILogEventEnricher> logEventEnrichers)
  : IServiceEndpoint
{
  public Task Handle(CancellationToken cancellationToken)
  {
    using (LogContext.Push(logEventEnrichers)) //bug also start new activity
    {
      return createSongProjectEndpoint.Handle(cancellationToken);
    }
  }
}