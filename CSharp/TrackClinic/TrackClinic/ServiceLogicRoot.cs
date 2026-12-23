using MongoDB.Driver;
using Serilog.Core.Enrichers;
using TrackClinic.EndpointHandlers;
using ILogger = Serilog.ILogger;

namespace TrackClinic;

public class ServiceLogicRoot : IAsyncDisposable
{
  private readonly ILogger _logger;
  private readonly SongDao _songDao;
  private readonly TrackClinicMetrics _trackClinicMetrics;

  public ServiceLogicRoot(string connectionString, ILogger logger)
  {
    _logger = logger;
    _trackClinicMetrics = new TrackClinicMetrics();
    MongoClient = new MongoClient(connectionString);
    _songDao = new SongDao(MongoClient, new MongoUrl(connectionString).DatabaseName);
  }

  public async Task EnsureDbConfigured(CancellationToken cancellationToken)
  {
    await _songDao.EnsureIndexesAsync(cancellationToken);
  }

  public MongoClient MongoClient { get; }

  public async ValueTask DisposeAsync()
  {
    MongoClient.Dispose();
    _trackClinicMetrics.Dispose();
  }

  public IServiceEndpoint CreateCreateSongProjectEndpoint(string artistName, CreateSongRequestDto? request,
    HttpContext httpContext)
  {
    return new LogContextEndpoint(
      new MeasuringEndpoint(
        new CreateSongProjectEndpoint(
          httpContext,
          artistName,
          request,
          _logger,
          _trackClinicMetrics,
          new TrackClinicCommandFactory(_songDao)),
        _trackClinicMetrics,
        "save"),
      [ArtistNameEnricher(artistName)]);
  }

  public IServiceEndpoint CreateGetSongDetailsEndpoint(HttpContext httpContext, string artistName, string songName)
  {
    return new LogContextEndpoint(
      new MeasuringEndpoint(
        new GetSongDetailsEndpoint(httpContext, artistName, songName, _songDao, _trackClinicMetrics),
        _trackClinicMetrics,
        "read"),
      [ArtistNameEnricher(artistName)]);
  }

  private static PropertyEnricher ArtistNameEnricher(string artistName)
  {
    return new PropertyEnricher("ArtistName", artistName);
  }
}