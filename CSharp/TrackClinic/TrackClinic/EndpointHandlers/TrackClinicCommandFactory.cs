namespace TrackClinic.EndpointHandlers;

public class TrackClinicCommandFactory(SongDao songDao, TrackClinicMetrics trackClinicMetrics)
{
  public SaveSongProjectCommand CreateSaveSongProjectCommand(
    string artistName,
    CreateSongRequestDto request,
    CreateSongProjectResponseInProgress responseInProgress)
  {
    return new SaveSongProjectCommand(trackClinicMetrics, request, artistName, songDao, responseInProgress);
  }
}