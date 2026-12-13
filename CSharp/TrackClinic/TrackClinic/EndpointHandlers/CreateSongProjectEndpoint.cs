using Serilog;
using ILogger = Serilog.ILogger;

namespace TrackClinic.EndpointHandlers;

public class CreateSongProjectEndpoint(
  string artistName,
  CreateSongRequestDto? request,
  SongDao songDao,
  ILogger logger) : IServiceEndpoint
{
  public async Task Handle(HttpContext httpContext, CancellationToken cancellationToken)
  {
    if (request == null)
    {
      await NullBodyResult().ExecuteAsync(httpContext);
    }
    else if (request.Title == null) //bug
    {
      await NullSongTitleResult().ExecuteAsync(httpContext);
    }
    else if (request.Title.IsWhiteSpace())
    {
      await WhitespaceSongTitleResult().ExecuteAsync(httpContext);
    }
    else
    {
      await songDao.SaveSong(artistName, request, cancellationToken);
      logger.Information("Created song project for {ArtistName}: {SongTitle}", artistName, request.Title);
      await Results.Created($"/api/v1/artists/{artistName}/songs/{request.Title}", null).ExecuteAsync(httpContext);
    }
  }

  private static IResult WhitespaceSongTitleResult()
  {
    return Results.ValidationProblem(
      new Dictionary<string, string[]>
      {
        ["title"] = ["The song title cannot be empty."]
      },
      detail: "Provide a valid song title.",
      title: "Invalid song title.");
  }

  private static IResult NullSongTitleResult()
  {
    return Results.ValidationProblem(
      new Dictionary<string, string[]>
      {
        ["title"] = ["The song title cannot be null."]
      },
      detail: "Provide a valid song title.",
      title: "Invalid song title.");
  }

  private static IResult NullBodyResult()
  {
    return Results.ValidationProblem(
      new Dictionary<string, string[]>
      {
        ["request"] = ["A request body is required."]
      },
      detail: "Provide a JSON request body with the song project details.",
      title: "Request body is missing.");
  }
}