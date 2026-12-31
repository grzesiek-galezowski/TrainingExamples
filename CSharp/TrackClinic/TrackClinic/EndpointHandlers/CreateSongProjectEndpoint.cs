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

  private async Task RejectRequestWith(IResult result)
  {
    //bug test Activity attaching to the parent
    metrics.RecordSongProjectValidationRejected();
    await result.ExecuteAsync(httpContext);
  }

  private async Task Save(CreateSongProjectRequestData requestData, CancellationToken cancellationToken)
  {
    var responseInProgress = new CreateSongProjectResponseInProgress(httpContext, metrics, logger);
    await trackClinicCommandFactory
      .CreateSaveSongProjectCommand(artistName, requestData, responseInProgress)
      .Execute(cancellationToken);
  }

  //bug test exception handler
}