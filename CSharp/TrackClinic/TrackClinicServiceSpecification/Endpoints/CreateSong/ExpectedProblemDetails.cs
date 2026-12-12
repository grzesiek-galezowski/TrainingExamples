using Microsoft.AspNetCore.Http;

namespace TrackClinicServiceSpecification.Endpoints.CreateSong;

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
}