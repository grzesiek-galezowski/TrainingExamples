using DemoUi.Adapters.Configuration;
using DemoUi.Adapters.Keycloak;
using DemoUi.Logic;
using Flurl.Http;
using Microsoft.Extensions.ServiceDiscovery.Http;

namespace DemoUi;

public class ServiceLogicRoot : IAsyncDisposable
{
  private readonly IFlurlClient _httpClient;
  private readonly TrafficGeneratorService _trafficGeneratorService;

  public ServiceLogicRoot(AppConfig appConfig,
    IServiceDiscoveryHttpMessageHandlerFactory serviceDiscoveryHttpMessageHandlerFactory,
    ILoggerFactory loggerFactory)
  {
    _httpClient = ClientWithServiceDiscovery(
      appConfig.TrackClinic.BaseUrl,
      appConfig.TrackClinic.Timeout,
      serviceDiscoveryHttpMessageHandlerFactory);
    var client = new TrackClinicApiClient(
      _httpClient,
      appConfig,
      loggerFactory.CreateLogger<TrackClinicApiClient>(),
      new CachingTokenClient(new KeycloakTokenClient(), appConfig.Keycloak),
      new DemoUiTelemetry());
    var trafficMetrics = new TrafficMetrics();
    var trafficLogs = new TrafficLogs();
    var trafficGeneratorService = new TrafficGeneratorService(
        client,
      loggerFactory.CreateLogger<TrafficGeneratorService>(),
      trafficMetrics,
      trafficLogs,
      new ContinuousTrafficTask(
        client,
        trafficMetrics,
        trafficLogs,
        loggerFactory.CreateLogger<ContinuousTrafficTask>()));
    _trafficGeneratorService = trafficGeneratorService;
  }

  public HomePagePresenter CreateHomePagePresenter() => new(_trafficGeneratorService);

  private static IFlurlClient ClientWithServiceDiscovery(Uri baseUrl, TimeSpan timeout,
    IServiceDiscoveryHttpMessageHandlerFactory serviceDiscoveryHandlerFactory)
  {
    var baseUrlString = baseUrl.ToString();
    var baseUri = new Uri(baseUrlString.EndsWith('/') ? baseUrlString : baseUrlString + "/");
    return new FlurlClient(new HttpClient(serviceDiscoveryHandlerFactory.CreateHandler(new HttpClientHandler()))
    {
      BaseAddress = baseUri,
      Timeout = timeout
    });
  }

  public async ValueTask DisposeAsync()
  {
    _httpClient.Dispose();
    await _trafficGeneratorService.DisposeAsync();
  }
}