using System.Text.Json;
using AwesomeAssertions;
using Flurl.Http;

namespace ServiceSpecificationBuildingBlocks.Operations;

public class HealthResponse(IFlurlResponse response, IHealthCheckTestCondition condition)
{
  public async Task ShouldBeHealthy()
  {
    response.StatusCode.Should().Be(200);
    (await IsBodyHealthy()).Should().BeTrue();
  }

  public async Task ShouldBeUnhealthy()
  {
    response.StatusCode.Should().Be(503);
    (await response.GetStringAsync()).Should().Be("Unhealthy");
  }

  public async Task<bool> IsHealthy()
  {
    return response.StatusCode == 200 && await IsBodyHealthy();
  }

  private async Task<bool> IsBodyHealthy()
  {
    return condition.IsSatisfied(await response.GetStringAsync());
  }

  public async Task<string> GetStatusMessage()
  {
    return $"HealthResponse: {response.StatusCode} + {await response.GetStringAsync()}";
  }
}