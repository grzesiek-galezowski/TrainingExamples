using Core.NullableReferenceTypesExtensions;
using OpenTelemetry.Exporter;
using ServiceBuildingBlocks;

namespace TrackClinic.Adapters.Configuration;

public record AppConfig
{
  public required DatabaseInfoConfig DatabaseInfo { get; init; }
  public LoggingConfig Logging { get; init; } = new();
  public KeycloakConfig Keycloak { get; init; } = new()
  {
    Authority = "http://localhost:8080/realms/track-clinic",
    MetadataAddress = "http://localhost:8080/realms/track-clinic/.well-known/openid-configuration",
    RequireHttpsMetadata = false
  };

  public OpenTelemetryConfig OpenTelemetry { get; init; } = new()
  {
    Endpoint = new Uri("http://localhost:9411/v1/traces"),
    Protocol = OtlpExportProtocol.HttpProtobuf
  };

  public static AppConfig From(ConfigurationManager builderConfiguration)
  {
    var appConfig = builderConfiguration.Get<AppConfig>().OrThrow();
    appConfig.Assert();
    return appConfig;
  }

  private void Assert()
  {
    ConfigOptionNullException.ThrowIfNull(Logging);
    ConfigOptionNullException.ThrowIfNull(DatabaseInfo);
    ConfigOptionNullOrWhiteSpaceException.ThrowIfNullOrWhiteSpace(DatabaseInfo.ConnectionString);
    ConfigOptionNullException.ThrowIfNull(Keycloak);
    Keycloak.Validate();
    ConfigOptionNullException.ThrowIfNull(OpenTelemetry);
    ConfigOptionNullException.ThrowIfNull(OpenTelemetry.Endpoint);
    ConfigOptionNotAbsoluteUriException.ThrowIfNotAbsolute(OpenTelemetry.Endpoint, nameof(OpenTelemetry.Endpoint));
    ConfigOptionOutOfRangeException.ThrowIfNotGreaterThanZero(
      OpenTelemetry.ScheduledDelayMilliseconds,
      nameof(OpenTelemetry.ScheduledDelayMilliseconds));
  }
}