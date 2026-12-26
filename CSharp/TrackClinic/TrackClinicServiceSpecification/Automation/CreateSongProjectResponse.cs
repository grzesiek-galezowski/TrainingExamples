using System.Diagnostics;
using System.Text.Json;
using AwesomeAssertions;
using AwesomeAssertions.Execution;
using Flurl.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TrackClinicServiceSpecification.Automation;

public class CreateSongProjectResponse(IFlurlResponse flurlResponse, ActivityTraceId traceIdUsedForRequest)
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
    await ShouldBeProblemDetails(message, 400, traceIdUsedForRequest);
  }

  public async Task ShouldBeServiceUnavailable(ProblemDetails expectedProblemDetails)
  {
    await ShouldBeProblemDetails(expectedProblemDetails, 503, traceIdUsedForRequest);
  }

  private async Task ShouldBeProblemDetails<T>(T expectedProblemDetails, int expectedStatusCode,
    ActivityTraceId expectedTraceId)
    where T : ProblemDetails
  {
    using (new AssertionScope())
    {
      flurlResponse.StatusCode.Should().Be(expectedStatusCode);
      var problemDetails = await flurlResponse.GetJsonAsync<T>();
      problemDetails.Should().BeEquivalentTo(
        expectedProblemDetails,
        options => options.Excluding(d => d.Extensions));
      var actualTraceId = problemDetails.Extensions.Should()
        .ContainKey("traceId")
        .WhoseValue.Should()
        .BeOfType<JsonElement>()
        .Which.GetString();
      actualTraceId.Should().NotBeNullOrWhiteSpace();
      var traceIdFromActivity = ParseTraceId(actualTraceId);
      traceIdFromActivity.Should().Be(expectedTraceId.ToString());
    }
  }

  private static string ParseTraceId(string actualTraceId)
  {
    return ActivityContext.Parse(actualTraceId, null).TraceId.ToString();
  }

  public async Task ShouldBeDuplicateEntryConflict(string artistName, string title)
  {
    await ShouldBeProblemDetails(
      new ProblemDetails
      {
        Status = StatusCodes.Status409Conflict,
        Title = "Song Project Already Exists",
        Detail = $"A song project with the title '{title}' already exists for artist '{artistName}'.",
        Type = "https://tools.ietf.org/html/rfc9110#section-15.5.10"
      }, 409, traceIdUsedForRequest);
  }
}