using ILogger = Serilog.ILogger;

namespace TrackClinic.EndpointHandlers;

public class CreateSongProjectEndpoint(
  HttpContext httpContext,
  string artistName,
  CreateSongRequestDto? request,
  ILogger logger,
  TrackClinicMetrics metrics,
  TrackClinicCommandFactory trackClinicCommandFactory) : IServiceEndpoint
{
  //bug validate headers (e.g. accept and content-type (??))
  public async Task Handle(CancellationToken cancellationToken)
  {
    if (request == null)
    {
      metrics.RecordSongProjectValidationRejected();
      await NullBodyResult().ExecuteAsync(httpContext);
    }
    else if (request.Title == null) //bug
    {
      metrics.RecordSongProjectValidationRejected();
      await NullSongTitleResult().ExecuteAsync(httpContext);
    }
    else if (request.Title.IsWhiteSpace())
    {
      metrics.RecordSongProjectValidationRejected();
      await WhitespaceSongTitleResult().ExecuteAsync(httpContext);
    }
    else
    {
      var responseInProgress = new CreateSongProjectResponseInProgress(httpContext, metrics, logger);
      await trackClinicCommandFactory
        .CreateSaveSongProjectCommand(artistName, request, responseInProgress)
        .Execute(cancellationToken);
    } //bug test Activity attaching to the parent
  }

  //bug test exception handler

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