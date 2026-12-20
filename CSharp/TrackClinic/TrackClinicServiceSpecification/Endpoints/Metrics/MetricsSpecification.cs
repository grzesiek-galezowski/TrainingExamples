using TrackClinicServiceSpecification.Automation;
using TrackClinic.EndpointHandlers;
using TddXt.AnyRoot;
using TddXt.AnyRoot.Strings;

namespace TrackClinicServiceSpecification.Endpoints.Metrics;

public class MetricsSpecification
{
  [Test]
  public async Task ShouldProvidePrometheusMetrics()
  {
    // GIVEN
    await using var driver = new TrackClinicDriver();
    await driver.Start();
    var artistName = Any.String();
    var songName = Any.String();

    // WHEN
    await driver.CreateSongProject(artistName, new CreateSongRequestDto(songName));
    (await driver.RequestRetrievalOfProjectDetails(artistName, Any.String())).ShouldBeNotFound();
    await driver.RetrieveProjectDetails(artistName, songName);
    await (await driver.RequestCreatingSongProject(artistName, null!)).ShouldBeValidationProblem(
      ExpectedProblemDetails.BodyIsMissing());

    driver.SimulateMongoFailure();
    await (await driver.RequestCreatingSongProject(artistName, new CreateSongRequestDto(Any.String())))
      .ShouldBeServiceUnavailable(ExpectedProblemDetails.DatabaseError());  // bug is there an error handling spec for this?
    (await driver.RequestRetrievalOfProjectDetails(artistName, songName)).ShouldBeInternalServerError(); // bug is there an error handling spec for this?

    var response = await driver.Operations.GetMetrics();

    // THEN
    await response.ShouldBeSuccessful();
    await response.ShouldContain("trackclinic_song_project_operations");
    await response.ShouldContain(@"outcome=""created""");
    await response.ShouldContain(@"outcome=""validation_rejected""");
    await response.ShouldContain(@"outcome=""storage_failed""");
    await response.ShouldContain("trackclinic_song_lookups");
    await response.ShouldContain(@"outcome=""found""");
    await response.ShouldContain(@"outcome=""not_found""");
    await response.ShouldContain(@"outcome=""failed""");
    await response.ShouldContain("trackclinic_song_database_operation_duration");
    await response.ShouldContain(@"operation=""read""");
    await response.ShouldContain(@"operation=""save""");
  }
}
