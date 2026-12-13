using Microsoft.AspNetCore.Http;

namespace TrackClinicServiceSpecification.Automation;

public static class ExpectedProblemDetails
{
  public static HttpValidationProblemDetails BodyIsMissing()
  {
    return new HttpValidationProblemDetails(new Dictionary<string, string[]>
    {
      ["request"] = ["A request body is required."]
    })
    {
      Detail = "Provide a JSON request body with the song project details.",
      Status = 400,
      Title = "Request body is missing.",
      Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1"
    };
  }

  public static HttpValidationProblemDetails InvalidSongTitle(string expectedMessage)
  {
    return new HttpValidationProblemDetails(new Dictionary<string, string[]>
    {
      ["title"] = [expectedMessage]
    })
    {
      Status = 400,
      Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
      Detail = "Provide a valid song title.",
      Title = "Invalid song title."
    };
  }
}