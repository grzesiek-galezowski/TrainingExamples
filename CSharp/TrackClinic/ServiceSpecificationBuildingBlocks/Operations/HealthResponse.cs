using AwesomeAssertions;
using Core.NullableReferenceTypesExtensions;
using Flurl.Http;

namespace ServiceSpecificationBuildingBlocks.Operations;

public class HealthResponse(IFlurlResponse response, IHealthCheckTestCondition condition)
{
  public async Task ShouldBeHealthy()
  {
    response.StatusCode.Should().Be(200);
    var result = await IsBodyHealthy();
    result.Value.Should().Be(HealthCheckMatchResult.Success);
  }

  public async Task ShouldBeUnhealthy()
  {
    response.StatusCode.Should().Be(503);
    new RawTextCondition("Unhealthy").IsSatisfied((await response.GetStringAsync())).Value
      .Should().Be(HealthCheckMatchResult.Success);
  }

  public async Task<bool> IsHealthy()
  {
    return response.StatusCode == 200 &&
           (await IsBodyHealthy()).Value.OrThrow().Equals(HealthCheckMatchResult.Success);
  }

  private async Task<HealthCheckMatchResult> IsBodyHealthy()
  {
    return condition.IsSatisfied(await response.GetStringAsync());
  }

  public async Task<string> GetStatusMessage()
  {
    return $"HealthResponse: {response.StatusCode} + {await response.GetStringAsync()}";
  }
}