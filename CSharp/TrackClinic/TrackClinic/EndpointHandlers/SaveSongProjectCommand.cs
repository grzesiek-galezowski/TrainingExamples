namespace TrackClinic.EndpointHandlers;

public class SaveSongProjectCommand(
  TrackClinicMetrics trackClinicMetrics,
  CreateSongRequestDto createSongRequestDto,
  string artistName,
  SongDao songDao,
  CreateSongProjectResponseInProgress responseInProgress)
{
  public async Task Execute(CancellationToken cancellationToken)
  {
    try
    {
      await songDao.SaveSong(artistName, createSongRequestDto, cancellationToken);
      await responseInProgress.ProjectSuccessfullyCreated(createSongRequestDto.Title, artistName);
    }
    catch(Exception e)
    {
      await responseInProgress.SavingSongProjectFailed(e);
    }

  }
}