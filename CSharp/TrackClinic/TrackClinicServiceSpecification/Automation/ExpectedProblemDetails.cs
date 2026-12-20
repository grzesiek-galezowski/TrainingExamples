using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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
      Status = StatusCodes.Status400BadRequest,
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
      Status = StatusCodes.Status400BadRequest,
      Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
      Detail = "Provide a valid song title.",
      Title = "Invalid song title."
    };
  }

  public static ProblemDetails DatabaseError()
  {
    return new ProblemDetails
    {
      Status = StatusCodes.Status503ServiceUnavailable,
      Title = "Database Error",
      Detail = "An error occurred while accessing the database. Please try again later.",
      Type = "https://tools.ietf.org/html/rfc9110#section-15.6.4"
    };
  }
}