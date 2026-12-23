using System.Diagnostics;
using Core.Maybe;

namespace TrackClinic.EndpointHandlers;

public class GetSongDetailsEndpoint(
  HttpContext httpContext,
  string name,
  string songName,
  SongDao dao,
  TrackClinicMetrics metrics) : IServiceEndpoint
{
  public async Task Handle(CancellationToken cancellationToken)
  {
    var stopwatch = Stopwatch.StartNew();
    try
    {
      var song = await dao.ReadSong(name, songName, cancellationToken);

      await song.MatchAsync(
        async dto =>
        {
          metrics.RecordSongLookupFound();
          await Results.Ok(dto).ExecuteAsync(httpContext);
        },
        async () =>
        {
          metrics.RecordSongLookupNotFound();
          await Results.NotFound().ExecuteAsync(httpContext);
        });
    }
    catch
    {
      metrics.RecordSongLookupFailed();
      throw; //bug add this scenario
    }
    finally
    {
      metrics.RecordSongReadDuration(stopwatch.Elapsed);
      stopwatch.Stop();
    }
      //bug error handling

  }
}