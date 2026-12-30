using System.Globalization;
using System.Text.RegularExpressions;
using AwesomeAssertions;

namespace DemoUiServiceSpecification.Automation;

public partial class ContinuousTrafficUiTestResponse(string content)
{
  public void ShouldShowAtLeastRequestCount(int minimumRequestCount)
  {
    content.Should().Contain("Live Request Activity Log");
    var requestCountMatch = MyRegex.Match(content);
    requestCountMatch.Success.Should().BeTrue();
    int.Parse(requestCountMatch.Groups[1].Value, CultureInfo.InvariantCulture).Should().BeGreaterThanOrEqualTo(minimumRequestCount);
  }

  [GeneratedRegex(@"\(Last (\d+) requests\)")]
  private static partial Regex MyRegex { get; }
}