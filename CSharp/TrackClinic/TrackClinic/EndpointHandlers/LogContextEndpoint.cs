using System.Collections.Immutable;
using Serilog.Context;
using Serilog.Core;

namespace TrackClinic.EndpointHandlers;

public class LogContextEndpoint(
  IServiceEndpoint createSongProjectEndpoint,
  ImmutableArray<ILogEventEnricher> logEventEnrichers)
  : IServiceEndpoint
{
  public Task Handle(HttpContext httpContext, CancellationToken cancellationToken)
  {
    using (LogContext.Push(logEventEnrichers))
    {
      return createSongProjectEndpoint.Handle(httpContext, cancellationToken);
    }
  }
}