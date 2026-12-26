using System.Diagnostics.Metrics;

namespace TrackClinic;

public sealed class TrackClinicMetrics : IDisposable
{
  public const string MeterName = "TrackClinic";

  private readonly Meter _meter;
  private readonly Counter<long> _songProjectOperations;
  private readonly Counter<long> _songLookups;
  private readonly Histogram<double> _songDatabaseOperationDuration;

  public TrackClinicMetrics()
  {
    _meter = new Meter(MeterName);
    _songProjectOperations = _meter.CreateCounter<long>("trackclinic_song_project_operations", "project");
    _songLookups = _meter.CreateCounter<long>("trackclinic_song_lookups", "lookup");
    _songDatabaseOperationDuration = _meter.CreateHistogram<double>("trackclinic_song_database_operation_duration", "s");
  }

  public void RecordSongProjectCreated() => RecordSongProjectOperation("created");

  public void RecordSongProjectValidationRejected() => RecordSongProjectOperation("validation_rejected");

  public void RecordSongProjectStorageFailed() => RecordSongProjectOperation("storage_failed");

  public void RecordSongLookupFound() => RecordSongLookup("found");

  public void RecordSongLookupNotFound() => RecordSongLookup("not_found");

  public void RecordSongLookupFailed() => RecordSongLookup("failed");

  public void RecordSongReadDuration(TimeSpan duration) => RecordSongOperation(duration, "read");

  public void RecordSongSaveDuration(TimeSpan duration) => RecordSongOperation(duration, "save");

  public void Dispose() => _meter.Dispose();

  private void RecordSongProjectOperation(string outcome) =>
    _songProjectOperations.Add(1, new KeyValuePair<string, object?>("outcome", outcome));

  private void RecordSongLookup(string outcome) =>
    _songLookups.Add(1, new KeyValuePair<string, object?>("outcome", outcome));

  public void RecordSongOperation(TimeSpan duration, string operation) =>
    _songDatabaseOperationDuration.Record(
      duration.TotalSeconds,
      new KeyValuePair<string, object?>("operation", operation));

  public void RecordSongProjectAlreadyExists()
  {
    RecordSongProjectOperation("already_exists");
  }
}