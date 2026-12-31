using Core.NullableReferenceTypesExtensions;
using Microsoft.Playwright;

namespace ServiceSpecificationBuildingBlocks.Browser;

public class HomePageObject(IPage page, string pageAddress)
{
  private const string ExpectedHeader = "TrackClinic Demo & Traffic Generator";

  public async Task<string> ReadPageContent()
  {
    return await page.InnerTextAsync("body");
  }

  public async Task WaitForSingleScenarioResultToAppear()
  {
    await page.WaitForSelectorAsync("text=Result:");
    await page.WaitForSelectorAsync("text=Get Song 2");
  }

  public async Task ClickRunSingleScenario()
  {
    await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Run Single Scenario" }).ClickAsync();
  }

  public async Task<string> RunBatchScenario(int scenarioCount)
  {
    await page.Locator("select.form-select").SelectOptionAsync(scenarioCount.ToString());
    await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Run Batch" }).ClickAsync();
    await WaitForRequestCount(scenarioCount * 4);
    return await ReadPageContent();
  }

  public async Task<string> RunContinuousTrafficUntilRequestCount(int minimumRequestCount)
  {
    await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Start Continuous Traffic" }).ClickAsync();
    try
    {
      await WaitForRequestCount(minimumRequestCount);
    }
    finally
    {
      await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Stop Traffic Stream" }).ClickAsync();
    }

    return await ReadPageContent();
  }

  private Task WaitForRequestCount(int minimumRequestCount)
  {
    return page.WaitForFunctionAsync(
      "minimum => { const match = document.body.innerText.match(/\\(Last (\\d+) requests\\)/); return match !== null && Number(match[1]) >= minimum; }",
      minimumRequestCount,
      new PageWaitForFunctionOptions { Timeout = 30_000 });
  }

  public async Task EnterSong2Name(string song2Name)
  {
    var song2Input = page.Locator("label:has-text('Song 2 Title') + input");
    await song2Input.FillAsync(song2Name);
  }

  public async Task EnterSong1Name(string song1Name)
  {
    var song1Input = page.Locator("label:has-text('Song 1 Title') + input");
    await song1Input.FillAsync(song1Name);
  }

  public async Task EnterArtistName(string artistName)
  {
    var artistInput = page.Locator("label:has-text('Artist Name') + input");
    await artistInput.FillAsync(artistName);
  }

  public async Task Load()
  {
    await page.GotoAsync(pageAddress);
    await page.WaitForSelectorAsync($"text={ExpectedHeader}");
    await WaitForInteractiveUi();
  }

  private async Task WaitForInteractiveUi()
  {
    var firstInput = page.Locator("input.form-input").Nth(0);
    var previousValue = await firstInput.InputValueAsync();
    await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "New Seed" }).ClickAsync();
    await page.WaitForFunctionAsync(
      "(previous) => document.querySelectorAll('input.form-input')[0].value !== previous",
      previousValue);
  }

  public static async Task<HomePageObject> Create(IBrowser browser, string pageAddress)
  {
    return new HomePageObject(await browser.NewPageAsync(), pageAddress);
  }
}