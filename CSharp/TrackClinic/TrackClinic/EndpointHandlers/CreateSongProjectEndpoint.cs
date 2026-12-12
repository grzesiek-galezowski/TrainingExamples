using Serilog;

namespace TrackClinic.EndpointHandlers;

public class CreateSongProjectEndpoint(string artistName, CreateSongRequestDto? request, SongDao songDao) : IServiceEndpoint
{
  public async Task Handle(HttpContext httpContext, CancellationToken cancellationToken)
  {
    if (request == null)
    {
      await Results.ValidationProblem(
          new Dictionary<string, string[]>
          {
            ["request"] = ["A request body is required."]
          },
          detail: "Provide a JSON request body with the song project details.",
          title: "Request body is missing.")
        .ExecuteAsync(httpContext);
    }
    else if (request.Title == null) //bug
    {
      await Results.ValidationProblem(
          new Dictionary<string, string[]>
          {
            ["title"] = ["The song title cannot be null."]
          },
          detail: "Provide a valid song title.",
          title: "Invalid song title.")
        .ExecuteAsync(httpContext);
    }
    else if (request.Title.IsWhiteSpace())
    {
      await Results.ValidationProblem(
          new Dictionary<string, string[]>
          {
            ["title"] = ["The song title cannot be empty."]
          },
          detail: "Provide a valid song title.",
          title: "Invalid song title.")
        .ExecuteAsync(httpContext);
    }
    else
    {
      await songDao.SaveSong(artistName, request, cancellationToken);
      Log.Information("Created song project for {ArtistName}: {SongTitle}", artistName, request.Title);
      await Results.Created($"/api/v1/artists/{artistName}/songs/{request.Title}", null).ExecuteAsync(httpContext);
    }
  }
}