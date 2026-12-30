using Core.Maybe;
using MongoDB.Driver;
using TrackClinic.EndpointHandlers;

namespace TrackClinic;

public class SongDao(MongoClient mongoClient, string databaseName)
{
  private readonly IMongoCollection<SongDetailsDto> _collection =
    mongoClient
      .GetDatabase(databaseName)
      .GetCollection<SongDetailsDto>("Songs");

  public Task EnsureIndexesAsync(CancellationToken cancellationToken)
  {
    var keys = Builders<SongDetailsDto>.IndexKeys
      .Ascending(song => song.Artist)
      .Ascending(song => song.Title);

    return _collection.Indexes.CreateOneAsync(
      new CreateIndexModel<SongDetailsDto>(keys, new CreateIndexOptions { Unique = true }),
      cancellationToken: cancellationToken);
  }

  public async Task<Maybe<SongDetailsDto>> ReadSong(string artistName, string songName,
    CancellationToken cancellationToken)
  {
    return (await (await _collection.FindAsync(
        s => s.Artist == artistName && s.Title == songName,
        cancellationToken: cancellationToken)
      ).FirstOrDefaultAsync(cancellationToken)).ToMaybe();
  }

  public async Task SaveSong(string artistName, CreateSongProjectRequestData request,
    Func<Task> onDuplicateKey,
    Func<Task> onSuccess,
    CancellationToken cancellationToken)
  {
    try
    {
      var song = SongDetailsDto.Initial(artistName, request.Title);
      await _collection.InsertOneAsync(song, cancellationToken: cancellationToken);
      await onSuccess();
    }
    catch (MongoWriteException e) when (e.WriteError.Category == ServerErrorCategory.DuplicateKey)
    {
      await onDuplicateKey();
    }
  }
}