namespace TrackClinic.EndpointHandlers;

//bug add the second command to the factory as well
public class TrackClinicCommandFactory(SongDao songDao)
{
  //bug what if this endpoint is invoked twice with the same parameters?
  public SaveSongProjectCommand CreateSaveSongProjectCommand(
    string artistName,
    CreateSongProjectRequestData request,
    CreateSongProjectResponseInProgress responseInProgress)
  {
    return new SaveSongProjectCommand(request, artistName, songDao, responseInProgress);
  }
}