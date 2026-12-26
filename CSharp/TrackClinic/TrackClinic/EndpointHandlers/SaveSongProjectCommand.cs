namespace TrackClinic.EndpointHandlers;

public class SaveSongProjectCommand(
  CreateSongProjectRequestData createSongRequest,
  string artistName,
  SongDao songDao,
  CreateSongProjectResponseInProgress responseInProgress)
{
  public async Task Execute(CancellationToken cancellationToken)
  {
    try
    {
      await songDao.SaveSong(
        artistName,
        createSongRequest,
        async () =>
        {
          await responseInProgress.SongProjectAlreadyExists(createSongRequest.Title, artistName);
        },
        async () =>
        {
          await responseInProgress.ProjectSuccessfullyCreated(createSongRequest.Title, artistName);
        },
        cancellationToken);
    }
    catch(Exception e)
    {
      await responseInProgress.SavingSongProjectFailed(e);
    }

  }
}