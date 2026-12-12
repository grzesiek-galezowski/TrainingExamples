using MongoDB.Driver;
using Serilog.Core.Enrichers;
using TrackClinic.EndpointHandlers;
using ILogger = Serilog.ILogger;

namespace TrackClinic;

public class ServiceLogicRoot : IAsyncDisposable
{
  private readonly SongDao _songDao;

  public ServiceLogicRoot(string connectionString, ILogger logger)
  {
    MongoClient = new MongoClient(connectionString);
    _songDao = new SongDao(MongoClient, new MongoUrl(connectionString).DatabaseName);
  }

  public MongoClient MongoClient { get; }

  public async ValueTask DisposeAsync()
  {
    MongoClient.Dispose();
  }

  public IServiceEndpoint CreateCreateSongProjectEndpoint(string artistName, CreateSongRequestDto? request)
  {
    return new LogContextEndpoint(
      new CreateSongProjectEndpoint(artistName, request, _songDao),
      [ArtistNameEnricher(artistName)]);
  }

  public IServiceEndpoint CreateGetSongDetailsEndpoint(string artistName, string songName)
  {
    return new LogContextEndpoint(
      new GetSongDetailsEndpoint(artistName, songName, _songDao),
      [ArtistNameEnricher(artistName)]);
  }

  private static PropertyEnricher ArtistNameEnricher(string artistName)
  {
    return new PropertyEnricher("ArtistName", artistName);
  }
}