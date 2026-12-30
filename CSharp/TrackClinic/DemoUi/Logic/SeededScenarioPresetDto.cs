namespace DemoUi.Logic;

public record SeededScenarioPresetDto(string Artist, string Song1, string Song2)
{
  public SeededScenarioPresetDto(SeededScenarioPreset preset)
  : this(preset.Artist, preset.Song1, preset.Song2)
  {
  }

  public string Artist { get; set; } = Artist;
  public string Song1 { get; set; } = Song1;
  public string Song2 { get; set; } = Song2;

  public SeededScenarioPreset ToSeededScenarioPreset()
  {
    return new SeededScenarioPreset(Artist, Song1, Song2);
  }
}