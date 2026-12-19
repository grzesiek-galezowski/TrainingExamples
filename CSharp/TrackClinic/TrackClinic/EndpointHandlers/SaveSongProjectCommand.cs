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
    }
    catch
    {
      trackClinicMetrics.RecordSongProjectStorageFailed(); //bug error handling (SimulateMongoDbFailure)
      throw; //bug do not throw here
    }

    await responseInProgress.ProjectSuccessfullyCreated(createSongRequestDto.Title, artistName);
  }
}