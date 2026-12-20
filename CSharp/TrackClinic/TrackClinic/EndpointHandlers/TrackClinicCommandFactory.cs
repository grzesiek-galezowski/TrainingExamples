namespace TrackClinic.EndpointHandlers;

//bug add the second command to the factory as well
public class TrackClinicCommandFactory(SongDao songDao, TrackClinicMetrics trackClinicMetrics)
{
  //bug what if this endpoint is invoked twice with the same parameters?
  public SaveSongProjectCommand CreateSaveSongProjectCommand(
    string artistName,
    CreateSongRequestDto request,
    CreateSongProjectResponseInProgress responseInProgress)
  {
    return new SaveSongProjectCommand(trackClinicMetrics, request, artistName, songDao, responseInProgress);
  }
}