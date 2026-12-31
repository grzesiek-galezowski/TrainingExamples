using Core.NullableReferenceTypesExtensions;
using ServiceBuildingBlocks;

namespace DemoUi.Adapters.Configuration;

public record AppConfig
{
  public LoggingConfig Logging { get; init; } = new();
  public OpenTelemetryConfig OpenTelemetry { get; init; } = new()
  {
    Endpoint = new Uri("http://localhost:9411/v1/traces"),
    Protocol = global::OpenTelemetry.Exporter.OtlpExportProtocol.HttpProtobuf
  };

  public TrackClinicConfig TrackClinic { get; init; } = new()
  {
    BaseUrl = new Uri("http://TrackClinicService")
  };
  public KeycloakConfig Keycloak { get; init; } = new()
  {
    Authority = new Uri("http://localhost:8080/realms/track-clinic"),
    MetadataAddress = new Uri("http://localhost:8080/realms/track-clinic/.well-known/openid-configuration")
  };

  public static AppConfig From(IConfiguration builderConfiguration)
  {
    var appConfig = builderConfiguration.Get<AppConfig>().OrThrow();
    appConfig.Assert();
    return appConfig;
  }

  public void Assert()
  {
    ConfigOptionNullException.ThrowIfNull(Logging);
    ConfigOptionNullException.ThrowIfNull(OpenTelemetry);
    OpenTelemetry.Validate();
    ConfigOptionNullException.ThrowIfNull(TrackClinic);
    ConfigOptionNullException.ThrowIfNull(TrackClinic.BaseUrl);
    ConfigOptionNullException.ThrowIfNull(Keycloak);
    Keycloak.Validate();
    ConfigOptionNotAbsoluteUriException.ThrowIfNotAbsolute(TrackClinic.BaseUrl, nameof(TrackClinic.BaseUrl));
    ConfigOptionNullException.ThrowIfNull(OpenTelemetry.Endpoint);
    ConfigOptionNotAbsoluteUriException.ThrowIfNotAbsolute(OpenTelemetry.Endpoint, nameof(OpenTelemetry.Endpoint));
    ConfigOptionOutOfRangeException.ThrowIfNotGreaterThanZero(
      OpenTelemetry.ScheduledDelayMilliseconds,
      nameof(OpenTelemetry.ScheduledDelayMilliseconds));
  }
}
