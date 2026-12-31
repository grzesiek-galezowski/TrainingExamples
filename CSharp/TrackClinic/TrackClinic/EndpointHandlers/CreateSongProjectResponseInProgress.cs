using ILogger = Serilog.ILogger;

namespace TrackClinic.EndpointHandlers;

public class CreateSongProjectResponseInProgress(HttpContext httpContext, TrackClinicMetrics metrics, ILogger logger)
{
  public async Task ProjectSuccessfullyCreated(string requestTitle, string artistName)
  {
    metrics.RecordSongProjectCreated();
    logger.Information("Created song project for {ArtistName}: {SongTitle}", artistName, requestTitle);
    await Results.Created(new Uri($"/api/v1/artists/{artistName}/songs/{requestTitle}"), null).ExecuteAsync(httpContext);
  }

  public async Task SavingSongProjectFailed(Exception exception)
  {
    metrics.RecordSongProjectStorageFailed(); //bug error handling (SimulateMongoDbFailure)
    logger.Error(exception, "Failed to save song project");
    await TypedResults.Problem(
      detail: "An error occurred while accessing the database. Please try again later.",
      statusCode: StatusCodes.Status503ServiceUnavailable,
      title: "Database Error").ExecuteAsync(httpContext);
  }

  public async Task SongProjectAlreadyExists(string title, string artistName)
  {
    metrics.RecordSongProjectAlreadyExists();
    logger.Warning(
      "Attempted to create a song project that already exists for {ArtistName}: {SongTitle}", //bug structural logging
      artistName,
      title);
    await TypedResults.Problem(
        detail: $"A song project with the title '{title}' already exists for artist '{artistName}'.",
        statusCode: StatusCodes.Status409Conflict,
        title: "Song Project Already Exists")
      .ExecuteAsync(httpContext);
  }
}