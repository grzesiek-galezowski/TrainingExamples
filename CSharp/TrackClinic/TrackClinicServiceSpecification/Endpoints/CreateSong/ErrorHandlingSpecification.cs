using TddXt.AnyRoot;
using TrackClinic.EndpointHandlers;
using TrackClinicServiceSpecification.Automation;

namespace TrackClinicServiceSpecification.Endpoints.CreateSong;

internal class ErrorHandlingSpecification
{
  [Test]
  public async Task ShouldReturnErrorWhenDatabaseFailsAnException()
  {
    //bug finish this test
    //GIVEN
    await using var driver = new TrackClinicDriver();
    await driver.Start();
    driver.SimulateMongoFailure();

    //WHEN
    var response = await driver.RequestCreatingSongProject(
      Any.Instance<string>(),
      Any.Instance<CreateSongRequestDto>());

    //THEN
    await response.ShouldBeServiceUnavailable(ExpectedProblemDetails.DatabaseError()); //bug should be 503?
  }
}