using ILogger = Serilog.ILogger;

namespace TrackClinic.EndpointHandlers;

public class CreateSongProjectResponseInProgress(HttpContext httpContext, TrackClinicMetrics metrics, ILogger logger)
{
  public Task ProjectSuccessfullyCreated(string requestTitle, string artistName)
  {
    metrics.RecordSongProjectCreated();
    logger.Information("Created song project for {ArtistName}: {SongTitle}", artistName, requestTitle);
    return Results.Created($"/api/v1/artists/{artistName}/songs/{requestTitle}", null).ExecuteAsync(httpContext);
  }
}