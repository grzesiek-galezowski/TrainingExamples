using System.Collections.Immutable;
using Serilog.Context;
using Serilog.Core;

namespace TrackClinic.EndpointHandlers;

public class LogContextEndpoint(
  IServiceEndpoint createSongProjectEndpoint,
  ImmutableArray<ILogEventEnricher> logEventEnrichers)
  : IServiceEndpoint
{
  public async Task Handle(CancellationToken cancellationToken)
  {
    using (LogContext.Push(logEventEnrichers)) //bug also start new activity
    {
      await createSongProjectEndpoint.Handle(cancellationToken);
    }
  }
}