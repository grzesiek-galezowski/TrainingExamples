using Microsoft.AspNetCore.Mvc;
using ILogger = Serilog.ILogger;

namespace TrackClinic.EndpointHandlers;

public class CreateSongProjectResponseInProgress(HttpContext httpContext, TrackClinicMetrics metrics, ILogger logger)
{
  public async Task ProjectSuccessfullyCreated(string requestTitle, string artistName)
  {
    metrics.RecordSongProjectCreated();
    logger.Information("Created song project for {ArtistName}: {SongTitle}", artistName, requestTitle);
    await Results.Created($"/api/v1/artists/{artistName}/songs/{requestTitle}", null).ExecuteAsync(httpContext);
  }

  public async Task SavingSongProjectFailed(Exception exception)
  {
    metrics.RecordSongProjectStorageFailed(); //bug error handling (SimulateMongoDbFailure)
    logger.Error(exception, "Failed to save song project");
    await TypedResults.Problem(new ProblemDetails
    {
      Status = StatusCodes.Status503ServiceUnavailable,
      Title = "Database Error",
      Detail = "An error occurred while accessing the database. Please try again later.",
      Type = "https://tools.ietf.org/html/rfc9110#section-15.6.4"
    }).ExecuteAsync(httpContext);
  }
}