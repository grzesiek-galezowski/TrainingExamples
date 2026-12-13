using TddXt.AnyRoot;
using TddXt.AnyRoot.Strings;
using TrackClinic.EndpointHandlers;
using TrackClinicServiceSpecification.Automation;

namespace TrackClinicServiceSpecification.Endpoints.CreateSong;

public class ValidationSpecification
{
  [TestCase(null)]
  [TestCase("")]
  public async Task ShouldRespondWithNotFoundWhenArtistNameIsInvalid(string? artistName)
  {
    // GIVEN
    await using var driver = await TrackClinicDriver.CreateInstance();
    await driver.Start();
    
    // WHEN
    var response = await driver.RequestCreatingSongProject(
      artistName, Any.Instance<CreateSongRequestDto>());
    
    // THEN
    response.ShouldBeNotFound();
  }

  [Test]
  public async Task ShouldRespondWithValidationProblemsWhenRequestIsNull()
  {
    // GIVEN
    await using var driver = await TrackClinicDriver.CreateInstance();
    await driver.Start();
    
    // WHEN
    var response = await driver.RequestCreatingSongProject(
      Any.String(),
      null!);
    
    // THEN
    await response.ShouldBeValidationProblem(ExpectedProblemDetails.BodyIsMissing());
  }

  [TestCase(null, "The song title cannot be null.")]
  [TestCase("", "The song title cannot be empty.")]
  [TestCase(" ", "The song title cannot be empty.")]
  public async Task ShouldRespondWithValidationProblemsWhenSongTitleIsInvalid(string? songTitle, string expectedMessage)
  {
    // GIVEN
    await using var driver = await TrackClinicDriver.CreateInstance();
    await driver.Start();
    
    // WHEN
    var response = await driver.RequestCreatingSongProject(
      Any.String(),
      new CreateSongRequestDto(songTitle!));
    
    // THEN
    await response.ShouldBeValidationProblem(ExpectedProblemDetails.InvalidSongTitle(expectedMessage));
  }
}