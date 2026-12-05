namespace DemoUi.Adapters.Configuration;

public record TrackClinicConfig
{
  public required Uri BaseUrl { get; init; }
  public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(15);
}
