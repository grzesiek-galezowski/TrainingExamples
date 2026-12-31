using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace TrackClinic.ContainerConfiguration;

public static class HealthChecksConfiguration
{
  private const string ReadyTagName = "ready";

  public static void AddTo(WebApplicationBuilder builder)
  {
    builder.Services.AddHealthChecks().AddMongoDb(
      ctx => ctx.GetRequiredService<ServiceLogicRoot>().MongoClient,
      tags: [ReadyTagName])
      .AddCheck<KeycloakHealthCheck>("keycloak");
  }

  public static void Map(WebApplication app)
  {
    app.MapHealthChecks(
      "/health/live",
      new HealthCheckOptions
      {
        Predicate = _ => false //only report that the service is live
      });
    app.MapHealthChecks(
      "/health/ready",
      new HealthCheckOptions
      {
        Predicate = check => check.Tags.Contains(ReadyTagName)
      });
  }
}