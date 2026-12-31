using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace TrackClinic.ContainerConfiguration;

public sealed class KeycloakHealthCheck(HttpClient httpClient) : IHealthCheck
{
  public async Task<HealthCheckResult> CheckHealthAsync(
    HealthCheckContext context,
    CancellationToken cancellationToken = default)
  {
    try
    {
      var response = await httpClient.GetAsync(
        "/realms/track-clinic/.well-known/openid-configuration",
        cancellationToken);

      if (!response.IsSuccessStatusCode)
      {
        return HealthCheckResult.Unhealthy(
          $"Discovery endpoint returned {response.StatusCode}");
      }

      return HealthCheckResult.Healthy();
    }
    catch (Exception ex)
    {
      return HealthCheckResult.Unhealthy(
        "Cannot reach Keycloak",
        ex);
    }
  }
}