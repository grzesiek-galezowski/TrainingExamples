namespace TrackClinic.EndpointHandlers;

public sealed record CreateSongProjectRequestData
{
  private CreateSongProjectRequestData(string title)
  {
    Title = title;
  }

  public string Title { get; }

  public readonly union ParseResult(Success, MissingBody, MissingTitle, EmptyTitle);
  public sealed record Success(CreateSongProjectRequestData Request);
  public sealed record MissingBody;
  public sealed record MissingTitle;
  public sealed record EmptyTitle;

  public static ParseResult Parse(CreateSongRequestDto? request)
  {
    if (request is null)
    {
      return new MissingBody();
    }

    if (request.Title is null)
    {
      return new MissingTitle();
    }

    if (request.Title.IsWhiteSpace())
    {
      return new EmptyTitle();
    }

    return new Success(new CreateSongProjectRequestData(request.Title));
  }
}