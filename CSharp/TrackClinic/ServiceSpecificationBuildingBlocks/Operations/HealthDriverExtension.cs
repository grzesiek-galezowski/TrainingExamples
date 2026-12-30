using Flurl.Http;
using NUnit.Framework;

namespace ServiceSpecificationBuildingBlocks.Operations;

public class HealthDriverExtension(
  FlurlClient client,
  string healthyString,
  IHealthCheckTestCondition healthCheckTestCondition,
  CancellationToken cancellationToken
)
{
  public async Task<HealthResponse> RequestHealthCheck(string urlSegment)
  {
    return new HealthResponse(
      await client.Request(urlSegment).AllowAnyHttpStatus().GetAsync(cancellationToken: cancellationToken),
      healthCheckTestCondition);
  }

  public async Task WaitForHealthCheck(string urlSegment, TimeSpan timeout)
  {
    using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
    cts.CancelAfter(timeout);
    using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(100));
    while (await timer.WaitForNextTickAsync(cts.Token))
    {
      try
      {
        var healthResponse = await RequestHealthCheck(urlSegment);
        if (await healthResponse.IsHealthy())
        {
          return;
        }
        else
        {
          await TestContext.Out.WriteLineAsync(
            $"Health check for '{urlSegment}' returned status \"{await healthResponse.GetStatusMessage()}\". Expected: \"{healthyString}\". Retrying...",
            cts.Token);
        }
      }
      catch (Exception ex)
      {
        await TestContext.Out.WriteLineAsync($"Health check for '{urlSegment}' failed: {ex.Message}. Retrying...", cts.Token);
      }
    }
  }
}