using Microsoft.AspNetCore.Http.HttpResults;

namespace TrackClinic.EndpointHandlers;

public static class Problems //bug decide whether this should be shared or per endpoint
{
  public static ValidationProblem WhitespaceSongTitleResult()
  {
    return TypedResults.ValidationProblem(
      new Dictionary<string, string[]>
      {
        ["title"] = ["The song title cannot be empty."]
      },
      detail: "Provide a valid song title.",
      title: "Invalid song title.");
  }

  public static ValidationProblem NullSongTitleResult()
  {
    return TypedResults.ValidationProblem(
      new Dictionary<string, string[]>
      {
        ["title"] = ["The song title cannot be null."]
      },
      detail: "Provide a valid song title.",
      title: "Invalid song title.");
  }

  public static ValidationProblem NullBodyResult()
  {
    return TypedResults.ValidationProblem(
      new Dictionary<string, string[]>
      {
        ["request"] = ["A request body is required."]
      },
      detail: "Provide a JSON request body with the song project details.",
      title: "Request body is missing.");
  }
}