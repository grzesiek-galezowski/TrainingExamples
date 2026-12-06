using System.Text.RegularExpressions;
using AwesomeAssertions;

namespace DemoUiServiceSpecification.Automation;

public class ContinuousTrafficUiTestResponse(string content)
{
  public void ShouldShowAtLeastRequestCount(int minimumRequestCount)
  {
    content.Should().Contain("Live Request Activity Log");
    var requestCountMatch = Regex.Match(content, @"\(Last (\d+) requests\)");
    requestCountMatch.Success.Should().BeTrue();
    int.Parse(requestCountMatch.Groups[1].Value).Should().BeGreaterThanOrEqualTo(minimumRequestCount);
  }
}