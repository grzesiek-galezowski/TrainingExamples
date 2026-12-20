using System.Text.Json;
using AwesomeAssertions;
using AwesomeAssertions.Execution;
using Flurl.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TrackClinicServiceSpecification.Automation;

public class CreateSongProjectResponse(IFlurlResponse flurlResponse)
{
  public void ShouldBeSuccess()
  {
    flurlResponse.StatusCode.Should().Be(201);
  }

  public void ShouldBeForbidden()
  {
    flurlResponse.StatusCode.Should().Be(403);
  }

  public void ShouldBeUnauthorized()
  {
    flurlResponse.StatusCode.Should().Be(401);
  }

  public void ShouldContainLinkTo(string artistName, string songName)
  {
    flurlResponse.Headers.Should().ContainSingle(tuple =>
      tuple.Name == "Location" && tuple.Value.Contains($"/api/v1/artists/{artistName}/songs/{songName}"));
  }

  public void ShouldBeNotFound()
  {
    flurlResponse.StatusCode.Should().Be(404);
  }

  public void ShouldBeInternalServerError()
  {
    flurlResponse.StatusCode.Should().Be(500);
  }

  public async Task ShouldBeValidationProblem(HttpValidationProblemDetails message)
  {
    await ShouldBeProblemDetails(message, 400);
  }

  public async Task ShouldBeServiceUnavailable(ProblemDetails expectedProblemDetails)
  {
    await ShouldBeProblemDetails(expectedProblemDetails, 503);
  }

  private async Task ShouldBeProblemDetails<T>(T expectedProblemDetails, int expectedStatusCode)
  where T : ProblemDetails
  {
    using (new AssertionScope())
    {
      flurlResponse.StatusCode.Should().Be(expectedStatusCode);
      var problemDetails = await flurlResponse.GetJsonAsync<T>();
      problemDetails.Should().BeEquivalentTo(
        expectedProblemDetails,
        options => options.Excluding(d => d.Extensions));
      problemDetails.Extensions.Should()
        .ContainKey("traceId")
        .WhoseValue.Should()
        .BeOfType<JsonElement>()
        .Which.GetString().Should()
        .NotBeNullOrWhiteSpace(); //bug maybe we could get this from activity.current.traceid?
    }
  }
}