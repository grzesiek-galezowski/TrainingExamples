using System.Diagnostics;
using Aspire.Hosting;
using Aspire.Hosting.Testing;
using AwesomeAssertions.Extensions;
using Flurl.Http;
using Microsoft.Extensions.Hosting;
using ServiceSpecificationBuildingBlocks.Operations;
using ServiceSpecificationBuildingBlocks.Zipkin;
using TrackClinic.AppHost;

namespace TrackClinic.AppHostSpecification.Automation;

public class AppHostDriver : IAsyncDisposable
{
  private static readonly TimeSpan HealthCheckTimeout = 60.Seconds();
  private readonly DistributedApplication _application;
  private readonly CancellationTokenSource _cancellationTokenSource;
  private readonly CancellationToken _cancellationToken;

  private readonly Lazy<FlurlClient> _demoUiClient;
  private readonly Lazy<FlurlClient> _trackClinicClient;
  private readonly Lazy<FlurlClient> _zipkinClient;
  private readonly Lazy<FlurlClient> _grafanaClient;
  private readonly Lazy<FlurlClient> _prometheusClient;
  private readonly Lazy<FlurlClient> _keycloakClient;

  public HealthDriverExtension DemoUiHealth => new(
    _demoUiClient.Value,
    "Healthy",
    IHealthCheckTestCondition.Text("Healthy"),
    _cancellationToken);

  public HealthDriverExtension TrackClinicHealth => new(
    _trackClinicClient.Value,
    "Healthy",
    IHealthCheckTestCondition.Text("Healthy"),
    _cancellationToken);

  public HealthDriverExtension PrometheusHealth => new(
    _prometheusClient.Value,
    "Prometheus Server is Healthy.\n",
    IHealthCheckTestCondition.Text("Prometheus Server is Healthy.\n"),
    _cancellationToken);

  public HealthDriverExtension ZipkinHealthCheck => new(
    _zipkinClient.Value,
    """
    {
      "status" : "UP",
      "zipkin" : {
        "status" : "UP",
        "details" : {
          "OpenTelemetryHttpCollector{}" : {
            "status" : "UP"
          },
          "InMemoryStorage{}" : {
            "status" : "UP"
          }
        }
      }
    }
    """,
    IHealthCheckTestCondition.Json(
      """
      {
        "status" : "UP",
        "zipkin" : {
          "status" : "UP",
          "details" : {
            "OpenTelemetryHttpCollector{}" : {
              "status" : "UP"
            },
            "InMemoryStorage{}" : {
              "status" : "UP"
            }
          }
        }
      }
      """),
    _cancellationToken);

  public HealthDriverExtension GrafanaHealthCheck => new(
    _grafanaClient.Value,
    """
    {
      "database": "ok"
    }
    """,
    IHealthCheckTestCondition.Json(
      """
      {
        "database": "ok"
      }
      """),
    _cancellationToken);

  public GuiDriverExtension Gui => new(DemoUiBaseAddress);

  public ZipkinDriverExtension Zipkin => new(
    _zipkinClient.Value,
    new ZipkinClient(ZipkinBaseAddress),
    _cancellationToken);

  public PrometheusDriverExtension Prometheus => new(_prometheusClient.Value, _cancellationToken);
  public GrafanaDriverExtension Grafana => new(_grafanaClient.Value, _cancellationToken);

  private Uri DemoUiBaseAddress => _application.GetEndpoint("DemoUi", "http");
  private string ZipkinBaseAddress => _application.GetEndpoint("zipkin", "http").ToString();

  public static async Task<AppHostDriver> CreateInstance()
  {
    var cancellationTokenSource = new CancellationTokenSource(
      Debugger.IsAttached ? 5.Minutes() : 2.Minutes());
    var cancellationToken = cancellationTokenSource.Token;

    var builder = await DistributedApplicationTestingBuilder
      .CreateAsync<Program>(cancellationToken);
    builder.Environment.EnvironmentName = Environments.Development;
    var application = await builder.BuildAsync(cancellationToken);
    return new AppHostDriver(application, cancellationTokenSource);
  }

  private AppHostDriver(DistributedApplication application, CancellationTokenSource cancellationTokenSource)
  {
    _application = application;
    _cancellationTokenSource = cancellationTokenSource;
    _cancellationToken = _cancellationTokenSource.Token;
    _demoUiClient = CreateLazyClient("DemoUi");
    _trackClinicClient = CreateLazyClient("TrackClinicService");
    _zipkinClient = CreateLazyClient("zipkin");
    _grafanaClient = CreateLazyClient("grafana");
    _prometheusClient = CreateLazyClient("prometheus");
    _keycloakClient = CreateLazyClient("keycloak");
  }

  public async Task Start()
  {
    await _application.StartAsync(_cancellationToken);
    await DemoUiHealth.WaitForHealthCheck("/health/ready", HealthCheckTimeout);
    await TrackClinicHealth.WaitForHealthCheck("/health/ready", HealthCheckTimeout);
    await ZipkinHealthCheck.WaitForHealthCheck("health", HealthCheckTimeout);
    await GrafanaHealthCheck.WaitForHealthCheck("/api/health", HealthCheckTimeout);
    await PrometheusHealth.WaitForHealthCheck("/-/healthy", HealthCheckTimeout);
    await WaitForKeycloakRealmReady(HealthCheckTimeout);
  }

  public async ValueTask DisposeAsync()
  {
    await _application.StopAsync(_cancellationToken);
    await _application.DisposeAsync();
    _cancellationTokenSource.Dispose();
  }

  private Lazy<FlurlClient> CreateLazyClient(string resourceName) =>
    new(() => new FlurlClient(_application.CreateHttpClient(resourceName)));

  private async Task WaitForKeycloakRealmReady(TimeSpan timeout)
  {
    using var cts = CancellationTokenSource.CreateLinkedTokenSource(_cancellationToken);
    cts.CancelAfter(timeout);
    using var timer = new PeriodicTimer(200.Milliseconds());

    while (await timer.WaitForNextTickAsync(cts.Token))
    {
      try
      {
        var response = await _keycloakClient.Value
          .Request("/realms/track-clinic/.well-known/openid-configuration")
          .AllowAnyHttpStatus()
          .GetAsync(cancellationToken: cts.Token);

        if (response.StatusCode == 200)
        {
          return;
        }
      }
      catch
      {
        // Keycloak may still be starting
      }
    }
  }

}