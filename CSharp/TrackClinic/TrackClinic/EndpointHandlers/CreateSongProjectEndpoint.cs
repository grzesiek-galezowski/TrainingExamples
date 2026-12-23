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
    await (CreateSongProjectRequestData.Parse(request) switch
    {
      CreateSongProjectRequestData.Success success => Save(success.Request, cancellationToken),
      CreateSongProjectRequestData.MissingBody => RejectRequestWith(Problems.NullBodyResult()),
      CreateSongProjectRequestData.MissingTitle => RejectRequestWith(Problems.NullSongTitleResult()),
      CreateSongProjectRequestData.EmptyTitle => RejectRequestWith(Problems.WhitespaceSongTitleResult())
    });
  }

  private Task RejectRequestWith(IResult result)
  {
    //bug test Activity attaching to the parent
    metrics.RecordSongProjectValidationRejected();
    return result.ExecuteAsync(httpContext);
  }

  private Task Save(CreateSongProjectRequestData requestData, CancellationToken cancellationToken)
  {
    var responseInProgress = new CreateSongProjectResponseInProgress(httpContext, metrics, logger);
    return trackClinicCommandFactory
      .CreateSaveSongProjectCommand(artistName, requestData, responseInProgress)
      .Execute(cancellationToken);
  }

  //bug test exception handler
}