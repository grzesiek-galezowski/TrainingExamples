using Core.Maybe;

namespace TrackClinic.EndpointHandlers;

public class GetSongDetailsEndpoint(string name, string songName, SongDao dao) : IServiceEndpoint
{
  public async Task Handle(HttpContext httpContext, CancellationToken cancellationToken)
  {
    var song = await dao.ReadSong(name, songName, cancellationToken);
    await song.SelectOrElse(Results.Ok, () => Results.NotFound()).ExecuteAsync(httpContext);
    //bug structural logging
    //bug metrics
    //bug validation
  }
}