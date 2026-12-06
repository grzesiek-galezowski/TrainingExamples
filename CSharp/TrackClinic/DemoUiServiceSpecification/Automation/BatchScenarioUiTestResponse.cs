using AwesomeAssertions;

namespace DemoUiServiceSpecification.Automation;

public class BatchScenarioUiTestResponse(string content)
{
  public void ShouldShowRequestCount(int expectedRequestCount)
  {
    content.Should().Contain($"(Last {expectedRequestCount} requests)");
  }
}