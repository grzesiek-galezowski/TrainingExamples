using Serilog;

namespace TrackClinic.EndpointHandlers;

public class CreateSongProjectEndpoint(string artistName, CreateSongRequestDto request, SongDao songDao) : IServiceEndpoint
{
  public async Task Handle(HttpContext httpContext, CancellationToken cancellationToken)
  {
    await songDao.SaveSong(artistName, request, cancellationToken);
    Log.Information("Created song project for {ArtistName}: {SongTitle}", artistName, request.Title);
    await Results.Created($"/api/v1/artists/{artistName}/songs/{request.Title}", null).ExecuteAsync(httpContext);
  }
}